using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IFoodOptionService
    {
        Task<List<FoodOptionDto>> GetAllAsync();
        Task<FoodOptionDto> GetByIdAsync(int foodOptionId);
        Task<FoodOptionDto> AddAsync(FoodOptionDto dto);
        Task UpdateAsync(int foodOptionId, FoodOptionDto dto);
        Task DeleteAsync(int foodOptionId);
    }
}