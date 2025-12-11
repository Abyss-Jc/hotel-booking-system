using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> AuthenticateAsync(string username, string password);
        Task<UserDto> RegisterCustomerAsync(CreateUserDto dto);
        Task<UserDto> GetUserByIdAsync(int userId);
        Task<List<UserDto>> GetAllUsersAsync();
        Task UpdateUserAsync(int userId, CreateUserDto dto);
        Task DeleteUserAsync(int userId);
        Task PromoteToAdminAsync(int userId);
    }
}