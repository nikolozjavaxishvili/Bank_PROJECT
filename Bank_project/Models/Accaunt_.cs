namespace Bank_project.Models
{
    public class Accaunt_
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public AccountType Type { get; set; }
        public AccountStatus Status { get; set; }
        public string Currency { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public enum AccountType
        {
            Checking,
            Savings
        }
        public enum AccountStatus
        {
            Active,
            Frozen,
            Closed
        }
    }
}
