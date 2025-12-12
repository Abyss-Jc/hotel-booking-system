using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Entities;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IHotelService
    {
        Task<List<HotelDto>> GetAllHotelsAsync();
        Task<Hotel?> GetHotelByIdAsync(int id);
        Task<HotelDto> AddHotelAsync(CreateHotelDto createDto);
        Task UpdateHotelAsync(UpdateHotelDto updateDto);
        Task DeleteHotelAsync(int id);
        // Devuelve las horas de reserva por defecto para un hotel dado
        Task<int> GetDefaultBookingHoursAsync(int? hotelId);
    }
}