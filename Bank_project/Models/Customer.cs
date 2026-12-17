using Microsoft.Identity.Client.NativeInterop;

namespace Bank_project.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Accaunt_> Accounts { get; set; } = new();
    }
}
