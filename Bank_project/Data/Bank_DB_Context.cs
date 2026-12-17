using Bank_project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.NativeInterop;



namespace Bank_project.Data;

public class Bank_DB_Context : DbContext
{
    public Bank_DB_Context(DbContextOptions<Bank_DB_Context> options) : base(options) 
    { 
    
    }

    public DbSet<Accaunt_> Accounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Customer> Costumers { get; set; }
    public DbSet<User> Users { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.Entity<Accaunt_>().Property(a => a.Balance).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.ReceivedAmount).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.ExchangeRate).HasPrecision(18, 6);


        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Email)
            .IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        modelBuilder.Entity<Accaunt_>()
            .HasIndex(a => a.AccountNumber)
            .IsUnique();
    }

}
