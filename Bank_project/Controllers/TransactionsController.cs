using Bank_project.Data;
using Bank_project.DTO;
using Bank_project.DTO.TransactionDTO;
using Bank_project.Models;
using Bank_project.Services;
using Bank_projectDTO.TransactionDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Bank_project.Models.Accaunt_;
using static Bank_project.Models.Transaction;

namespace Bank_project.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly Bank_DB_Context _context;

        public TransactionsController(Bank_DB_Context context)
        {
            _context = context;
        }

        [HttpPost("deposit")]
        public async Task<ActionResult<TransactionResponse>> Deposit(DepositRequest request)
        {
            var customerId = User.GetCustomerId();

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.AccountNumber);

            if (account == null || account.CustomerId != customerId)
                return NotFound("Account not found.");

            if (account.Status != AccountStatus.Active)
                return BadRequest("Account is not active.");

            account.Balance += request.Amount;

            var transaction = new Transaction
            {
                Type = TransactionType.Deposit,
                Status = TransactionStatus.Completed,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                ToAccountId = account.Id,
                ToAccount = account
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByReference),
                new { referenceId = transaction.ReferenceId }, ToResponse(transaction));
        }

        [HttpPost("withdraw")]
        public async Task<ActionResult<TransactionResponse>> Withdraw(WithdrawRequest request)
        {
            var customerId = User.GetCustomerId();

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.AccountNumber);

            if (account == null || account.CustomerId != customerId)
                return NotFound("Account not found.");

            if (account.Status != AccountStatus.Active)
                return BadRequest("Account is not active.");

            if (account.Balance < request.Amount)
                return BadRequest("Insufficient funds.");

            account.Balance -= request.Amount;

            var transaction = new Transaction
            {
                Type = TransactionType.Withdrawal,
                Status = TransactionStatus.Completed,
                Amount = request.Amount,
                CreatedAt = DateTime.UtcNow,
                FromAccountId = account.Id,
                FromAccount = account
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetByReference),
                new { referenceId = transaction.ReferenceId }, ToResponse(transaction));
        }

        [HttpPost("transfer")]
        public async Task<ActionResult<TransactionResponse>> Transfer(TransferRequest request)
        {
            var customerId = User.GetCustomerId();

            if (request.FromAccountNumber == request.ToAccountNumber)
                return BadRequest("Cannot transfer to the same account.");

            var from = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.FromAccountNumber);
            var to = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == request.ToAccountNumber);

            // The sender must be yours. The receiver can be anyone's account.
            if (from == null || from.CustomerId != customerId)
                return NotFound("Sender account not found.");

            if (to == null)
                return NotFound("Receiver account not found.");

            if (from.Status != AccountStatus.Active || to.Status != AccountStatus.Active)
                return BadRequest("Both accounts must be active.");

            if (from.Balance < request.Amount)
                return BadRequest("Insufficient funds.");

            var rate = CurrencyConverter.GetRate(from.Currency, to.Currency);
            var received = CurrencyConverter.Convert(request.Amount, rate);

            if (received <= 0)
                return BadRequest("Amount is too small to convert.");

            using var dbTransaction = await _context.Database.BeginTransactionAsync();

            try
            {
                from.Balance -= request.Amount;
                to.Balance += received;

                var transaction = new Transaction
                {
                    Type = TransactionType.Transfer,
                    Status = TransactionStatus.Completed,
                    Amount = request.Amount,
                    Description = request.Description,
                    CreatedAt = DateTime.UtcNow,
                    FromAccountId = from.Id,
                    FromAccount = from,
                    ToAccountId = to.Id,
                    ToAccount = to,
                    ReceivedAmount = received,
                    ExchangeRate = rate
                };

                _context.Transactions.Add(transaction);
                await _context.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                return CreatedAtAction(nameof(GetByReference),
                    new { referenceId = transaction.ReferenceId }, ToResponse(transaction));
            }
            catch
            {
                await dbTransaction.RollbackAsync();
                throw;
            }
        }

        [HttpGet("account/{accountNumber}")]
        public async Task<ActionResult<List<TransactionResponse>>> GetByAccount(string accountNumber)
        {
            var customerId = User.GetCustomerId();

            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);

            if (account == null || account.CustomerId != customerId)
                return NotFound("Account not found.");

            var transactions = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .Where(t => t.FromAccountId == account.Id || t.ToAccountId == account.Id)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return transactions.Select(ToResponse).ToList();
        }

        [HttpGet("{referenceId:guid}")]
        public async Task<ActionResult<TransactionResponse>> GetByReference(Guid referenceId)
        {
            var customerId = User.GetCustomerId();

            var transaction = await _context.Transactions
                .Include(t => t.FromAccount)
                .Include(t => t.ToAccount)
                .FirstOrDefaultAsync(t => t.ReferenceId == referenceId);

            // Visible only if it involves one of your accounts
            if (transaction == null ||
                (transaction.FromAccount?.CustomerId != customerId &&
                 transaction.ToAccount?.CustomerId != customerId))
                return NotFound();

            return ToResponse(transaction);
        }

        private static TransactionResponse ToResponse(Transaction t)
        {
            return new TransactionResponse
            {
                ReferenceId = t.ReferenceId,
                Type = t.Type,
                Status = t.Status,
                Amount = t.Amount,
                ReceivedAmount = t.ReceivedAmount,
                ExchangeRate = t.ExchangeRate,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                FromAccountNumber = t.FromAccount?.AccountNumber,
                ToAccountNumber = t.ToAccount?.AccountNumber
            };
        }
    }
}