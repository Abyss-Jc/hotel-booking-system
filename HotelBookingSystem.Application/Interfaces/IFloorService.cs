using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Entities;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IFloorService
    {
        Task<List<FloorDto>> GetAllFloorsByHotelAsync(int hotelId);
        Task<FloorDto> GetFloorByIdAsync(int floorId);
        Task<FloorDto> AddFloorDtoAsync(int hoteId, int flooorNumber, string description);
        Task UpdateFloorAsync(FloorDto floorDto);
        
        
        
    }
    
    
    }
