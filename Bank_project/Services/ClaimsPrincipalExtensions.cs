using System.Security.Claims;

namespace Bank_project.Services
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetCustomerId(this ClaimsPrincipal user)
        {
            var value = user.FindFirst("customerId")?.Value;
            return int.TryParse(value, out var id)
                ? id
                : throw new InvalidOperationException("customerId claim is missing.");
        }
    }
}