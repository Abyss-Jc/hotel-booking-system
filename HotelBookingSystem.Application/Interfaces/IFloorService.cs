using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Entities;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IFloorService
    {
        Task<List<FloorDto>> GetFloorsByHotelAsync(int hotelId);
        Task<FloorDto> GetFloorByIdAsync(int floorId);
        Task<FloorDto> AddFloorAsync(int hoteId, string description);
        Task UpdateFloorAsync(int id, string description);

        Task DeleteFloorAsync(int id);



    }
    
    
    }
