using KotaKing.Api.DTOs;
using KotaKing.Api.Models;
using KotaKing.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KotaKing.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize] // Require auth for orders
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            return Ok(await _orderService.GetOrders(User.Identity.Name)); // UserId from JWT
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderDTO orderDTO)
        {
            return Ok(await _orderService.CreateOrder(orderDTO, User.Identity.Name));
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")] // Admin only for status updates
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            await _orderService.UpdateOrderStatus(id, status);
            return NoContent();
        }

        // NEW: Confirm payment after PayFast/Ozow success
        [HttpPost("{id}/confirm-payment")]
        public async Task<IActionResult> ConfirmPayment(int id, [FromBody] PaymentConfirmDTO dto)
        {
            await _orderService.ConfirmPayment(id, dto.PaymentReference, User.Identity!.Name!);
            return Ok(new { Message = "Payment confirmed! Your kota is being prepared." });
        }

        // DTO used for the confirm-payment endpoint
        public class PaymentConfirmDTO
        {
            public string PaymentReference { get; set; } = string.Empty;
        }


    }
}