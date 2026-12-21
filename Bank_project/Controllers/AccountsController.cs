using Bank_project.Infrastructure.Persistence;
using Bank_project.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Bank_project.Application.DTOs.Accounts;
using Bank_project.Domain.Entities;
using Bank_project.Domain.Enums;
namespace Bank_project.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly BankDbContext _context;

        private static readonly string[] AllowedCurrencies = { "USD", "EUR", "GEL" };

        public AccountsController(BankDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<AccountResponse>> Create(CreateAccountRequest request)
        {
            var currency = request.Currency.ToUpper();

            if (!AllowedCurrencies.Contains(currency))
            {
                return BadRequest("Currency not supported.");
            }

            var account = new Account
            {
                AccountNumber = GenerateAccountNumber(),
                Type = request.Type,
                Currency = currency,
                Balance = 0,
                Status = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow,
                CustomerId = User.GetCustomerId()
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = account.Id }, ToResponse(account));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AccountResponse>> GetById(int id)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null || account.CustomerId != User.GetCustomerId())
            {
                return NotFound();
            }

            return ToResponse(account);
        }

        [HttpGet("my")]
        public async Task<ActionResult<List<AccountResponse>>> GetMine()
        {
            var customerId = User.GetCustomerId();

            var accounts = await _context.Accounts
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();

            return accounts.Select(ToResponse).ToList();
        }

        private static string GenerateAccountNumber()
        {
            // 10 random digits, e.g. "4821937560"
            return Random.Shared.NextInt64(1_000_000_000, 10_000_000_000).ToString();
        }

        private static AccountResponse ToResponse(Account account)
        {
            return new AccountResponse
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                Type = account.Type,
                Status = account.Status,
                Currency = account.Currency,
                Balance = account.Balance,
                CreatedAt = account.CreatedAt,
                CustomerId = account.CustomerId
            };
        }
    }
}