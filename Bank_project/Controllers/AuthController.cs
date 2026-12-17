using Bank_project.Data;
using Bank_project.DTO.AuthDTO;
using Bank_project.DTO;
using Bank_project.Models;
using Bank_project.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bank_project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Bank_DB_Context _context;
        private readonly TokenService _tokenService;

        public AuthController(Bank_DB_Context context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var emailTaken = await _context.Users.AnyAsync(u => u.Email == email)
                || await _context.Costumers.AnyAsync(c => c.Email == email);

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
            var user = new Models.User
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

        private AuthResponse BuildResponse(Models.User user)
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