using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IBookingService
    {
        Task<BookingDto> CreateBookingAsync(int roomId, int userId, DateTimeOffset checkIn, int durationHours, int foodOptionId);
        Task<List<BookingDto>> GetBookingsByUserAsync(int userId);
        Task<string> GenerateBookingCodeAsync();
        Task CancelBookingAsync(int bookingId);
        Task<BookingDto> GetBookingByCodeAsync(string bookingCode);
        Task CompleteBookingAsync(int bookingId);
        Task<List<BookingDto>> GetActiveBookingsByHotel(int hotelId);
        Task<BookingDto> UpdateBookingAsync(UpdateBookingDto updateDto);
        Task<List<BookingDto>> GetBookingsByStatusAndHotelAsync(int hotelId, BookingStatus status);
    }
}