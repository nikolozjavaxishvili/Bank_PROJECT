using Bank_project.Data;
using Bank_project.DTO.Customers_DTO;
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
        private readonly Bank_DB_Context _context;

        public CustomersController(Bank_DB_Context context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public async Task<ActionResult<CustomerResponse>> GetMe()
        {
            var customer = await _context.Costumers.FindAsync(User.GetCustomerId());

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