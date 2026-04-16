using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SzakdolgozatBackend.Data;
using SzakdolgozatBackend.DTOs;
using SzakdolgozatBackend.Models;

namespace SzakdolgozatBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProjectsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        //GET methods

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Project>>> GetAllProjects()
        {
            var projects = await _context.Projects
                .Include(p => p.Category)
                .Include(p => p.User)
                .Include(p => p.Tools)
                .Include(p => p.Materials)
                .Include(p => p.Gallery)
                .AsNoTracking()
                .Select(p => new ProjectResponseDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    TotalCost = p.TotalCost,
                    Hours = p.Hours,
                    Minutes = p.Minutes,
                    CoverImageUrl = p.CoverImageUrl,
                    Username = p.Username,
                    Category = p.Category.Name,
                    Tools = p.Tools,
                    Materials = p.Materials,
                    Gallery = p.Gallery,
                    Rating = 5.3
                })
                .ToListAsync();

            return Ok(projects);
        }

        [HttpGet("user/{username}")]
        public async Task<ActionResult<IEnumerable<Project>>> GetUserProjects(string username)
        {
            var userProjects = await _context.Projects
                .Where(p => p.Username == username)
                .Include(p => p.Category)
                .Include(p => p.User)
                .AsNoTracking()
                .ToListAsync();

            if (userProjects == null || !userProjects.Any())
            {
                return NotFound("Projects with your username not found");
            }
            return Ok(userProjects);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Project>> GetProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.User)
                .Include(p => p.Category)
                .Include(p => p.Materials)
                .Include(p => p.Tools)
                .Include(p => p.Gallery)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (project == null)
            {
                return NotFound();
            }

            return Ok(project);
        }

        //POST methods
        [HttpPost]

        public async Task<ActionResult<Project>> CreateProject([FromBody] ProjectCreateDto dto)
        {
            var project = new Project
            {
                Title = dto.Title,
                Description = dto.Description,
                Date = dto.Date,
                TotalCost = dto.TotalCost,
                Hours = dto.Hours,
                Minutes = dto.Minutes,
                Username = dto.Username,
                Category_id = dto.CategoryId,
                CoverImageUrl = dto.CoverImageUrl,
                Gallery = new List<ProjectImage>(),
                Tools = new List<Tool>(),
                Materials = new List<Material>(),
            };

            foreach (var url in dto.GalleryUrls)
            {
                project.Gallery.Add(new ProjectImage { ImageUrl = url });
            }
            foreach (var tool in dto.Tools)
            {
                project.Tools.Add(new Tool { Name = tool });
            }
            foreach (var material in dto.Materials)
            {
                project.Materials.Add(new Material
                {
                    Name = material.Name,
                    Amount = material.Amount,
                    Unit = material.Unit,
                });
            }

            _context.Projects.Add(project);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Kiolvassuk a "belső" hibát, amit az SQL szerver üzent, és azt küldjük vissza!
                var valosHiba = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest($"Adatbázis hiba történt: {valosHiba}");
            }

            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
        }

        //Delete Method
        [HttpDelete("{id}")]
        //[Authorize]
        public async Task<IActionResult> DeleteProject(int id)
        {
            var project = await _context.Projects
                .Include(p => p.Gallery)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (project == null)
            {
                return NotFound(new { message = "Project not found!" });
            }

            if (!string.IsNullOrEmpty(project.CoverImageUrl))
            {
                DeleteFileFromServer(project.CoverImageUrl);
            }

            foreach (var image in project.Gallery)
            {
                if (!string.IsNullOrEmpty(image.ImageUrl))
                {
                    DeleteFileFromServer(image.ImageUrl);
                }
            }


            _context.Projects.Remove(project);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return BadRequest(new { message = "Error during delete your project!" });
            }

            return Ok(new { message = "Project deleted!" });
        }

        private void DeleteFileFromServer(string fileUrl)
        {   
            var filePath = Path.Combine(_env.WebRootPath, fileUrl.TrimStart('/'));

            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
