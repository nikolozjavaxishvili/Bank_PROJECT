using System.ComponentModel.DataAnnotations;
using Bank_project.Domain.Enums;

namespace Bank_project.Application.DTOs.Transactions;

public class WithdrawRequest
{
    [Required]
    [StringLength(10, MinimumLength = 10)]
    public string AccountNumber { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal Amount { get; set; }
}