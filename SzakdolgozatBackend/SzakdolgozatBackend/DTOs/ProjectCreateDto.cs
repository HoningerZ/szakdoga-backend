using SzakdolgozatBackend.Models;

namespace SzakdolgozatBackend.DTOs
{
    public class ProjectCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Username { get; set; } = string.Empty;
        public int TotalCost { get; set; }
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int CategoryId { get; set; }
        public string? CoverImageUrl { get; set; }
        public List<string> GalleryUrls { get; set; } = new List<string>();
        public List<MaterialCreateDto> Materials { get; set; } = new List<MaterialCreateDto>();
        public List<string> Tools { get; set; } = new List<string>();
    }
}
