using static Bank_project.Models.Accaunt_;

namespace Bank_project.DTO.Accaunt_DTO
{
    public class AccountResponse
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public AccountType Type { get; set; }
        public AccountStatus Status { get; set; }
        public string Currency { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CustomerId { get; set; }
    }
}
