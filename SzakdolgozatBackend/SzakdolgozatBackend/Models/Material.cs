using System.Text.Json.Serialization;

namespace SzakdolgozatBackend.Models
{
    public class Material
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Amount { get; set; }
        public string Unit { get; set; }
        public int ProjectId { get; set; }

        [JsonIgnore]
        public Project Project { get; set; } = new Project();
    }
}
