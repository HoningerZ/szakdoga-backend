using System.ComponentModel.DataAnnotations.Schema;

namespace SzakdolgozatBackend.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }

        [NotMapped]
        public double AverageRate { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
        public ICollection<Rating> GivenRatings { get; set; } = new List<Rating>();    
    }
}
