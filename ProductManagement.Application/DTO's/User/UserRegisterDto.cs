using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTO_s.User
{
    public class RegisterUserDto
    {
        [Required, MinLength(3)]
        public string Username { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(3)]
        public string Password { get; set; }
    }
}
