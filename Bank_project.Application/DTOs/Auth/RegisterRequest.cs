using System.ComponentModel.DataAnnotations;
namespace Bank_project.Application.DTOs.Auth
{
    public class RegisterRequest
    {
        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required, MinLength(8), MaxLength(72)]
        public string Password { get; set; } = string.Empty;
    }
}
