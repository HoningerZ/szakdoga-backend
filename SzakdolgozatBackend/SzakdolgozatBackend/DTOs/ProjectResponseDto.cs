using SzakdolgozatBackend.Models;

namespace SzakdolgozatBackend.DTOs
{
    public class ProjectResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public int TotalCost { get; set; }
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public string CoverImageUrl { get; set; }
        public string Username { get; set; }
        public string Category { get; set; }
        public double Rating { get; set; }
        public ICollection<Tool> Tools { get; set; }
        public ICollection<Material> Materials { get; set; }
        public ICollection<ProjectImage> Gallery { get; set; }
    }
}
