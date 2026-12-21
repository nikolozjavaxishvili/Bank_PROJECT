using System.ComponentModel.DataAnnotations;

namespace Bank_project.Application.DTOs.Transactions
{
    public class DepositRequest
    {
        [Required]
        [StringLength(10, MinimumLength = 10)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        [Range(typeof(decimal), "0.01", "1000000000")]
        public decimal Amount { get; set; }
    }
}