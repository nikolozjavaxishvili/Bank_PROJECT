using System.ComponentModel.DataAnnotations;

namespace Bank_project.DTO.TransactionDTO;

public class TransferRequest
{
    [Required]
    [StringLength(10, MinimumLength = 10)]
    public string FromAccountNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(10, MinimumLength = 10)]
    public string ToAccountNumber { get; set; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal Amount { get; set; }

    [StringLength(200)]
    public string? Description { get; set; }
}