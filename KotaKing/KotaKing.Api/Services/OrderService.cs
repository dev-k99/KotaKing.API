using AutoMapper;
using KotaKing.Api.Data;
using KotaKing.Api.DTOs;
using KotaKing.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KotaKing.Api.Services
{
    public class OrderService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<OrderDTO>> GetOrders(string userId)
        {
            return await _context.Orders.Where(o => o.UserId == userId)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem)
                .Select(o => _mapper.Map<OrderDTO>(o)).ToListAsync();
        }

        public async Task<OrderDTO> CreateOrder(OrderDTO orderDTO, string userId)
        {
            var order = _mapper.Map<Order>(orderDTO);
            order.UserId = userId;
            order.CreatedAt = DateTime.UtcNow;
            order.Status = "Pending";
            order.PaymentStatus = PaymentStatus.Pending;



            // Apply Student Discount if Wed/Sun
            if (IsStudentDiscountDay(order.CreatedAt) &&
             !string.IsNullOrWhiteSpace(order.User?.StudentNumber))
            {
                order.IsStudentDiscountApplied = true;
                order.Total *= 0.85m; // 15% off
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return _mapper.Map<OrderDTO>(order);
        }

        public async Task UpdateOrderStatus(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                await _context.SaveChangesAsync();
            }
        }
        public async Task ConfirmPayment(int orderId, string paymentReference, string userId)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            if (order == null)
                throw new UnauthorizedAccessException("Order not found or doesn't belong to you.");

            // In production: verify paymentReference with PayFast/Ozow signature here

            order.PaymentStatus = PaymentStatus.Paid;
            order.PaymentReference = paymentReference;
            order.Status = "Confirmed"; // or "Preparing"

            await _context.SaveChangesAsync();
        }

        private bool IsStudentDiscountDay(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Wednesday || date.DayOfWeek == DayOfWeek.Sunday;
        }
    }
}