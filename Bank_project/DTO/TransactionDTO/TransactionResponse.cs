using Bank_project.Models;
using static Bank_project.Models.Transaction;

namespace Bank_project.DTO.TransactionDTO;

public class TransactionResponse
{
    public Guid ReferenceId { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? FromAccountNumber { get; set; }
    public string? ToAccountNumber { get; set; }
    public decimal? ReceivedAmount { get; set; }
    public decimal? ExchangeRate { get; set; }
}