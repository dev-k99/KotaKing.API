using Microsoft.AspNetCore.Identity;

namespace KotaKing.Api.Models
{
    public class User : IdentityUser
    {
        public string? StudentNumber { get; set; } // For discount verification
        public ICollection<Order> Orders { get; set; } = new List<Order>(); // Relationship: 1 User to many Orders
    }
}