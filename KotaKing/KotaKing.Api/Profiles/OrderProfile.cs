using AutoMapper;
using KotaKing.Api.Models;
using KotaKing.Api.DTOs;

namespace KotaKing.Api.Profiles
{
    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            CreateMap<Order, OrderDTO>();
            CreateMap<OrderDTO, Order>();
            CreateMap<OrderItem, OrderItemDTO>();
            CreateMap<OrderItemDTO, OrderItem>();
            CreateMap<MenuItem, MenuItemDTO>();
            CreateMap<MenuItemDTO, MenuItem>();
        }
    }
}