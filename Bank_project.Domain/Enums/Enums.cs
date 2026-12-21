namespace Bank_project.Domain.Enums 
{ 
    public enum AccountType { Checking, Savings }
    public enum AccountStatus { Active, Frozen, Closed }
    public enum TransactionType { Deposit, Withdrawal, Transfer }
    public enum TransactionStatus { Pending, Completed, Failed }
    public enum UserRole { Customer, Admin }
}