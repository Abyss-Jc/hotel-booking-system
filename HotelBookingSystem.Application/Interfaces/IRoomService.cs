using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IRoomService
    {
        Task<List<RoomDto>> SearchAvailableRoomsAsync(int? hotelId, int? roomTypeId, DateTimeOffset checkIn, int durationHours);
        Task<RoomDto> GetRoomByIdAsync(int roomId);
        Task<RoomDto> AddRoomAsync(CreateRoomDto dto);
        Task UpdateRoomAsync(UpdateRoomDto dto);
        Task DeleteRoomAsync(int roomId);
        Task<RoomAvailabilityDto> CheckAvailabilityAsync(int roomId, DateTimeOffset checkIn, int durationHours);
        Task<List<RoomDto>> GetRoomsByHotelAsync(int hotelId);
        Task<List<RoomDto>> GetRoomsByFloorAsync(int floorId);
        Task<int> GetDefaultHoursAsync(int roomId);
    }}
