using Bank_project.Application.DTOs.Customers;
using Bank_project.Application.Services;
using Bank_project.Domain.Entities;
using Bank_project.Domain.Enums;
using Bank_project.Infrastructure.Persistence;
using Bank_project.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bank_project.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly BankDbContext _context;

        public CustomersController(BankDbContext context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public async Task<ActionResult<CustomerResponse>> GetMe()
        {
            var customer = await _context.Customers.FindAsync(User.GetCustomerId());

            if (customer == null)
            {
                return NotFound();
            }

            return new CustomerResponse
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                DateOfBirth = customer.DateOfBirth,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}