namespace SzakdolgozatBackend.Models
{
    public class Rating
    {
        public string Username { get; set; }
        public User User { get; set; }

        public int Project_id { get; set; }
        public Project Project { get; set; }

        public int Value { get; set; }
        public string Comment { get; set; }


    }
}
