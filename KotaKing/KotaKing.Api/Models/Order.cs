using System.ComponentModel.DataAnnotations;

namespace KotaKing.Api.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string UserId { get; set; } = string.Empty; // FK to User (ASP.NET Identity UserId)
        public User User { get; set; } = null!; // Navigation
        [Required]
        public decimal Total { get; set; } = 0; // Sum of OrderItems Subtotal
        public string DeliveryAddress { get; set; } = string.Empty; // e.g., "123 Township Street, PE"
        public string Status { get; set; } = "Pending"; // Pending, Preparing, OnTheWay, Delivered
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsStudentDiscountApplied { get; set; } = false; // 15% off on Wed/Sun
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); // Relationship: 1 Order to many OrderItems


       

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string? PaymentReference { get; set; } // From PayFast

    }
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Failed,
        Refunded
    }

}