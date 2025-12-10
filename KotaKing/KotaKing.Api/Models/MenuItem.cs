using System.ComponentModel.DataAnnotations;

namespace KotaKing.Api.Models
{
    public class MenuItem
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty; // e.g., "Basic Kota"
        [Required]
        public decimal Price { get; set; } = 0; // e.g., 30.00
        public string Description { get; set; } = string.Empty; // e.g., "Quarter loaf with chips and russian"
        public string Category { get; set; } = string.Empty; // e.g., "Kota", "Chips"
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); // Relationship: 1 MenuItem to many OrderItems
    }
}