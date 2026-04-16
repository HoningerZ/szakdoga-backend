namespace SzakdolgozatBackend.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public int TotalCost { get; set; }
        public int Hours { get; set; }
        public int Minutes  { get; set; }
        public string CoverImageUrl { get; set; }

        public string Username { get; set; }
        public User User { get; set; }
        public int Category_id { get; set; }
        public Category Category { get; set; }

        public ICollection<Tool> Tools { get; set; } = new List<Tool>();
        public ICollection<Material> Materials { get; set; } = new List<Material>();
        public ICollection<Rating> Ratings { get; set; }
        public ICollection<ProjectImage> Gallery {  get; set; } = new List<ProjectImage>();

    }
}
