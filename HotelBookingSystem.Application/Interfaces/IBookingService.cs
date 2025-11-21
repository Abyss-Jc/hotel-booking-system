using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Domain.Entities;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IBookingService
    {
        
        Task<Booking> CreateBookingAsync(int roomId, int userId, DateTimeOffset
            checkIn, int durationHours, int foodOptionId);
        
        Task<List<Booking>> GetBookingsByUserAsync(int userId);
        
        Task<string> GenerateBookingCodeAsync();
        
        
        
    }
}