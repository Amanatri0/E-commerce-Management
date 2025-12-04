using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTO_s.User
{
    internal class CreateUserDto
    {
        [Required(ErrorMessage ="Please enter a name")]
        [MinLength(3, ErrorMessage = "Userame cannot be less than 3 characters")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage ="Please enter a alphanumeric pasword (eg:- V12#@DAxwdwQ*#%!3) ")]
        [MinLength(4, ErrorMessage ="Please provide alteast 4 characters")]
        public string Password { get; set; }
        
    }
}
