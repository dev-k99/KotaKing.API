namespace KotaKing.Api.DTOs
{
    public class OrderItemDTO
    {
        public int Id { get; set; }
        public int Quantity { get; set; } = 1;
        public string Customizations { get; set; } = string.Empty; // e.g., "Extra cheese, no atchar"
        public decimal Subtotal { get; set; }
        public int MenuItemId { get; set; }
        public MenuItemDTO? MenuItem { get; set; }
    }
}