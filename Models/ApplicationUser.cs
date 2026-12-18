using Microsoft.AspNetCore.Identity;

namespace AspCoreFirstApp2526.Models;

public class ApplicationUser : IdentityUser
{
    public string? City { get; set; }

    // Logical reference to Customer.Id (rental.db). No FK: it lives in another database.
    public int? CustomerId { get; set; }
}
