using Bank_project.Application.Common.Interfaces;
using Bank_project.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bank_project.Infrastructure.Persistence
{
    public class BankDbContext : DbContext, IApplicationDbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Account>().Property(a => a.Balance).HasPrecision(18, 2);
            modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
            modelBuilder.Entity<Transaction>().Property(t => t.ReceivedAmount).HasPrecision(18, 2);
            modelBuilder.Entity<Transaction>().Property(t => t.ExchangeRate).HasPrecision(18, 6);


            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Email)
                .IsUnique();
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();
        }
    }
}