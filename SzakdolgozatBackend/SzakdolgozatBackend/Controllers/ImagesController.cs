using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static System.Net.Mime.MediaTypeNames;

namespace SzakdolgozatBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public ImagesController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadImages(
            IFormFile? coverImage,
            List<IFormFile>? galleryImages)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            string webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            string uploadsFolder = Path.Combine(webRootPath, "ProjectImages");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            string coverUrl = null;
            var galleryUrls = new List<string>();

            if (coverImage != null && coverImage.Length > 0)
            {
                var extension = Path.GetExtension(coverImage.FileName).ToLowerInvariant();
                if (allowedExtensions.Contains(extension))
                {
                    string newFileName = Guid.NewGuid().ToString() + extension;
                    string filePath = Path.Combine(uploadsFolder, newFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await coverImage.CopyToAsync(stream);
                    }
                    coverUrl = $"/ProjectImages/{newFileName}";
                }
            }


            if (galleryImages != null && galleryImages.Count > 0)
            {
                foreach (var file in galleryImages)
                {
                    if (file.Length > 0)
                    {
                        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                        if (!allowedExtensions.Contains(extension)) continue;

                        string newFilename = Guid.NewGuid().ToString() + extension;
                        string filePath = Path.Combine(uploadsFolder, newFilename);


                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        galleryUrls.Add($"/ProjectImages/{newFilename}");
                    }

                }
            }

            if (string.IsNullOrEmpty(coverUrl) && galleryUrls.Count > 0)
            {
                coverUrl = galleryUrls[0];
            }

            return Ok(new 
            {
                CoverUrl = coverUrl,
                GalleryUrls = galleryUrls
            });
        }
    }
}
