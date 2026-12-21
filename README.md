# Bank API

A banking REST API built with **C#, ASP.NET Core and Entity Framework Core**, organized in layers (Clean Architecture). Customers can register, open accounts in different currencies, deposit, withdraw, and transfer money, including transfers between currencies. Every money movement leaves a permanent record.

I built this as a portfolio project to practice the parts of backend development that matter most in a banking system: data integrity, authentication, authorization, and safe handling of money.

## Features

- **Authentication:** register and log in with email and password, JWT bearer tokens
- **Accounts:** open Checking or Savings accounts in USD, EUR or GEL
- **Deposits and withdrawals** with balance and status checks
- **Transfers** between accounts, atomic (all or nothing), with automatic **currency conversion**
- **Transaction history** per account, and receipts looked up by a public reference ID
- **Ownership rules:** a customer can only see and use their own accounts
- **Swagger UI** with an Authorize button for testing

## Tech stack

| Area | Choice |
|---|---|
| Language / framework | C#, ASP.NET Core Web API (.NET 10) |
| Data access | Entity Framework Core (code-first migrations) |
| Database | SQL Server (LocalDB by default) |
| Authentication | JWT bearer tokens |
| Password hashing | BCrypt (BCrypt.Net-Next) |
| API documentation | OpenAPI + Swagger UI |

## Project structure

The solution is split into four projects. Dependencies point inward: the Domain project depends on nothing.

```
Bank_project.slnx
├── Bank_project                 Api: controllers, Program.cs, token service, settings
├── Bank_project.Application     DTOs, interfaces (IApplicationDbContext), currency conversion
├── Bank_project.Domain          Entities and enums, no dependencies
└── Bank_project.Infrastructure  EF Core DbContext, migrations, dependency registration
```

| Project | References |
|---|---|
| `Bank_project.Domain` | nothing |
| `Bank_project.Application` | Domain |
| `Bank_project.Infrastructure` | Application |
| `Bank_project` (Api) | Application, Infrastructure |

## Getting started

### Prerequisites

- .NET 10 SDK
- SQL Server LocalDB (installed with Visual Studio) or any SQL Server instance
- The EF Core CLI tool: `dotnet tool install --global dotnet-ef`

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/nikolozjavaxishvili/Bank_PROJECT.git
   cd Bank_PROJECT
   ```

2. Set the JWT signing key. It is **not** stored in the repository. Use any random string of at least 32 characters:
   ```bash
   dotnet user-secrets set "Jwt:Key" "your-long-random-secret-key-at-least-32-chars" --project Bank_project
   ```

3. Check the connection string in `Bank_project/appsettings.json` (the default points to LocalDB):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=BankDb;Trusted_Connection=True;TrustServerCertificate=True"
   }
   ```

4. Create the database. The migrations live in the Infrastructure project, and the Api project is the startup project:
   ```bash
   dotnet ef database update --project Bank_project.Infrastructure --startup-project Bank_project
   ```

5. Run the API:
   ```bash
   dotnet run --project Bank_project
   ```

6. Open Swagger at `https://localhost:<port>/swagger` (the port is printed in the console).

### Trying it out

1. `POST /api/Auth/register` to create a user and receive a token.
2. Click **Authorize** in Swagger and paste the token (just the token, without the word "Bearer").
3. `POST /api/Accounts` to open an account, then use the deposit, withdraw and transfer endpoints.

## API overview

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| POST | `/api/Auth/register` | Create a customer and login, returns a token | No |
| POST | `/api/Auth/login` | Log in, returns a token | No |
| GET | `/api/Customers/me` | View my own profile | Yes |
| POST | `/api/Accounts` | Open a new account | Yes |
| GET | `/api/Accounts/{id}` | View one of my accounts | Yes |
| GET | `/api/Accounts/my` | List my accounts | Yes |
| POST | `/api/Transactions/deposit` | Deposit into one of my accounts | Yes |
| POST | `/api/Transactions/withdraw` | Withdraw from one of my accounts | Yes |
| POST | `/api/Transactions/transfer` | Transfer from my account to any account | Yes |
| GET | `/api/Transactions/account/{accountNumber}` | Transaction history of one of my accounts | Yes |
| GET | `/api/Transactions/{referenceId}` | A single transaction receipt | Yes |

Accounts are identified by their **account number** in requests and responses, not by internal database IDs.

## Design decisions

**Layered architecture.** Domain holds the entities and enums and depends on nothing. Application defines what the system needs (DTOs, `IApplicationDbContext`) without knowing how it is done. Infrastructure implements the database access with EF Core and SQL Server. The Api project wires everything together. Changing the database technology would not touch the Domain or Application code.

**Separate DTOs from database models.** Request DTOs contain only the fields a client may send, so a client can never set a balance, status or transaction date (protection against overposting). Response DTOs contain only what is safe to show, and avoid circular references between customers and accounts.

**`User` and `Customer` are separate.** A `User` is a login (email, password hash, role). A `Customer` is the person the bank holds accounts for. Authentication data stays apart from banking data, and the token carries a `customerId` claim used for ownership checks.

**Passwords are hashed with BCrypt**, never stored in plain text. Login returns the same error for an unknown email and a wrong password, so the API does not reveal which emails are registered.

**The JWT signing key lives in user secrets**, not in source control. Tokens are validated for issuer, audience, signature and lifetime, with no extra clock tolerance.

**Ownership is enforced on every endpoint.** If an account is not yours, the API answers `404 Not Found` instead of `403`, so account numbers and IDs cannot be probed.

**Money is stored as `decimal(18,2)`**, never `float` or `double`, to avoid rounding errors.

**Transactions are immutable.** A transaction is never edited or deleted once created. The `Amount` is always positive and the transaction `Type` defines the direction.

**Transfers are atomic.** The debit, the credit and the transaction record are saved inside one database transaction, so either all of it happens or none of it does.

**Currency conversion records what happened.** The sender is debited in their own currency and the receiver is credited in theirs. Each transfer stores the received amount and the exchange rate used, so old transfers can always be explained even if rates change later.

**Unique indexes protect data in the database itself**, for example on emails and account numbers, not only in application code.

## Current limitations

- **No concurrency control.** Two simultaneous withdrawals can both pass the balance check and overdraw an account. The planned fix is optimistic concurrency with a `RowVersion` column on `Account`.
- **Business logic still lives in the controllers.** Moving it into Application services (and then into use-case handlers) is the next refactor.
- **Exchange rates are a fixed table in code**, not a live rate service.
- **Deposits are self-service** for the account owner. A real bank would restrict deposits to tellers or payment processors.
- **No admin features yet.** A role exists, but there are no admin endpoints.
- **Transaction history is not paginated.**
- **No idempotency keys.** A client that retries a timed-out transfer could send it twice.
- **No automated tests yet.**

## Roadmap

- Move business rules into the `Account` entity (`Deposit`, `Withdraw`) and into Application services
- FluentValidation and a request/handler pattern for use cases
- Global exception handling with a consistent error format
- Email verification and one-time passwords (OTP)
- Background jobs (cleanup of expired codes, email queue)
- Real-time transaction notifications with SignalR
- Unit and integration tests
- Concurrency control with `RowVersion`
- Cleaner Swagger documentation (`ProducesResponseType`, XML comments)

## License

This project is for learning and portfolio purposes.
