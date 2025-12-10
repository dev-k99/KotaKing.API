using System.ComponentModel.DataAnnotations;

namespace KotaKing.Api.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int Quantity { get; set; } = 1; // e.g., 2 kotal
        public string Customizations { get; set; } = string.Empty; // e.g., "Extra cheese, no atchar" (JSON string for flexibility)
        public decimal Subtotal { get; set; } = 0; // Price * Quantity
        public int MenuItemId { get; set; } // FK to MenuItem
        public MenuItem MenuItem { get; set; } = null!; // Navigation property
        public int OrderId { get; set; } // FK to Order
        public Order Order { get; set; } = null!; // Navigation property
    }
}