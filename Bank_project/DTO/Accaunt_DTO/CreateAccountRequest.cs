using System.ComponentModel.DataAnnotations;
using static Bank_project.Models.Accaunt_;

namespace Bank_project.DTO.Accaunt_DTO
{
    public class CreateAccountRequest
    {
        
        [Required]
        public AccountType Type { get; set; }

        [Required, StringLength(3, MinimumLength = 3)]
        public string Currency { get; set; } = string.Empty;
    }
}
