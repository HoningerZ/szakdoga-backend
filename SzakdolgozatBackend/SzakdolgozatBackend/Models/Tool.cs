using System.Text.Json.Serialization;

namespace SzakdolgozatBackend.Models
{
    public class Tool
    {
        //Félkész
        public int Id { get; set; }
        public string Name { get; set; }
        public int ProjectId { get; set; }
        [JsonIgnore]
        public Project Project { get; set; }

    }
}
