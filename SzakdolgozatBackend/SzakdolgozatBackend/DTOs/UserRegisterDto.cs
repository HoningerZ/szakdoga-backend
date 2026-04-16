using System.ComponentModel.DataAnnotations;

namespace SzakdolgozatBackend.DTOs
{
    public class UserRegisterDto
    {
        [Required(ErrorMessage = "Username is required!")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Name is required!")]
        public string Name { get; set; }

        [Required(ErrorMessage = "All passwords are required!")]
        [MinLength(6, ErrorMessage = "Passwords should be 6 character at least")]
        public string Password { get; set; }

        [Required(ErrorMessage = "All passwords are required!")]
        [MinLength(6, ErrorMessage = "Passwords should be 6 character at least")]
        public string PasswordAgain { get; set; }

        [Required(ErrorMessage = "Email is required!")]
        [EmailAddress(ErrorMessage = "Email format is invalid")]
        public string Email { get; set; }
        public string Phone { get; set; }

    }
}
