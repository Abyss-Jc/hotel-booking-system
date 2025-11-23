using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IFoodOrderService
    {
        Task<FoodOrderDto> CreateFoodOrderAsync(CreateFoodOrderDto dto);
        Task<List<FoodOrderDto>> GetOrdersByBookingAsync(int bookingId);
        Task<int> GetRemainingMealsAsync(int bookingId);
        Task CancelOrderAsync(int orderId);
    }
}