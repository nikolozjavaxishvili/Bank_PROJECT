using Bank_project.Domain.Enums;

namespace Bank_project.Domain.Entities
{
    public class Transaction
    {
        public int Id { get; set; }
        public Guid ReferenceId { get; set; } = Guid.NewGuid();
        public TransactionType Type { get; set; }
        public TransactionStatus Status { get; set; }
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? FromAccountId { get; set; }
        public Account? FromAccount { get; set; }
        public int? ToAccountId { get; set; }
        public Account? ToAccount { get; set; }
        public decimal? ReceivedAmount { get; set; }
        public decimal? ExchangeRate { get; set; }


        
    }
}
