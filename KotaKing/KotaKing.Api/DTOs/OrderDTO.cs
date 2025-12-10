using KotaKing.Api.Models;

namespace KotaKing.Api.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public decimal Total { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; }
        public bool IsStudentDiscountApplied { get; set; }
        public List<OrderItemDTO> OrderItems { get; set; } = new();

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;
        public string? PaymentReference { get; set; }
    }
}