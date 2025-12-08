using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IRoomTypeService
    {
        Task<List<RoomTypeDto>> GetAllRoomTypesAsync();
        Task<RoomTypeDto?> GetRoomTypeByNameAsync(string typeName);
    }
}