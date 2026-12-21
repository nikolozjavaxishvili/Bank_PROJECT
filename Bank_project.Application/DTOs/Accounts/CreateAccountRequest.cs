using System.ComponentModel.DataAnnotations;
using Bank_project.Domain.Enums;

namespace Bank_project.Application.DTOs.Accounts
{
    public class CreateAccountRequest
    {
        
        [Required]
        public AccountType Type { get; set; }

        [Required, StringLength(3, MinimumLength = 3)]
        public string Currency { get; set; } = string.Empty;
    }
}
