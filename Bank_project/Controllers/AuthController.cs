using Bank_project.Application.DTOs.Auth;
using Bank_project.Domain.Entities;
using Bank_project.Domain.Enums;
using Bank_project.Infrastructure.Persistence;
using Bank_project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bank_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly BankDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(BankDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var emailTaken = await _context.Users.AnyAsync(u => u.Email == email)
                || await _context.Customers.AnyAsync(c => c.Email == email);

            if (emailTaken)
                return Conflict("This email is already registered.");

            var customer = new Customer
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = email,
                DateOfBirth = request.DateOfBirth,
                CreatedAt = DateTime.UtcNow
            };

            // Models.User: inside a controller, plain "User" also means the logged-in person
            var user = new User
            {
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = UserRole.Customer,
                CreatedAt = DateTime.UtcNow,
                Customer = customer
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(BuildResponse(user));
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return Unauthorized("Invalid email or password.");

            return Ok(BuildResponse(user));
        }

        private AuthResponse BuildResponse(User user)
        {
            var (token, expiresAt) = _tokenService.CreateToken(user);

            return new AuthResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                Email = user.Email,
                Role = user.Role.ToString()
            };
        }
    }
}