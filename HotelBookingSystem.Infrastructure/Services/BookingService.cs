
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> CreateBookingAsync(int roomId, int userId, DateTimeOffset checkIn, int durationHours,
            int foodOptionId)
        {
            if (durationHours <= 0)
                throw new ArgumentException("Duration must be positive");

            if (checkIn < DateTimeOffset.UtcNow.AddHours(-1))
                throw new ArgumentException("Check-in cannot be in the past");


            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var room = await _context.Rooms
                    .Include(r => r.Bookings)
                    .FirstOrDefaultAsync(r => r.RoomId == roomId);

                if (room == null)
                    throw new KeyNotFoundException("Room not found");

                if (!room.IsAvailable)
                    throw new InvalidOperationException("Room is not available");


                var checkOut = checkIn.AddHours(durationHours);

                var hasOverlap = await _context.Bookings
                    .Where(b => b.RoomId == roomId && b.BookingStatus == BookingStatus.Active)
                    .AnyAsync(b => checkIn < b.CheckOutDate && checkOut > b.CheckInDate);

                if (hasOverlap)
                    throw new InvalidOperationException("Room is not available for the selected dates");


                var foodOption = await _context.FoodOptions.FindAsync(foodOptionId);
                if (foodOption == null)
                    throw new KeyNotFoundException("Food option not found");


                var booking = new Booking
                {
                    BookingCode = await GenerateBookingCodeAsync(),
                    UserId = userId,
                    RoomId = roomId,
                    CheckInDate = checkIn,
                    DurationHours = durationHours,
                    CheckOutDate = checkOut,
                    BookingStatus = BookingStatus.Active,
                    FoodOptionId = foodOptionId,
                    CreatedAt = DateTimeOffset.UtcNow,
                    CreatedBy = userId
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                return booking;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Booking>> GetBookingsByUserAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.Floor)
                .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .Where(b => b.UserId == userId && b.BookingStatus != BookingStatus.Cancelled)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<string> GenerateBookingCodeAsync()
        {
            var code = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            while (await _context.Bookings.AnyAsync(b => b.BookingCode == code))
            {
                code = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
            }

            return code;
        }
        
        public async Task CancelBookingAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
                throw new KeyNotFoundException("Booking not found");

            if (booking.BookingStatus == BookingStatus.Cancelled)
                throw new InvalidOperationException("Booking is already cancelled");

            booking.BookingStatus = BookingStatus.Cancelled;
            

            await _context.SaveChangesAsync();
        }
        
        public async Task<Booking> GetBookingByCodeAsync(string bookingCode)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.Floor)
                .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found");

            return booking;
        }
        
        public async Task CompleteBookingAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
                throw new KeyNotFoundException("Booking not found");

            if (booking.BookingStatus != BookingStatus.Active)
                throw new InvalidOperationException("Only active bookings can be completed");

            booking.BookingStatus = BookingStatus.Completed;

            await _context.SaveChangesAsync();
        }

        public async Task<List<Booking>> GetActiveBookingsByHotel(int hotelId)
        {
            if(!await _context.Hotels.AnyAsync(h => h.HotelId == hotelId))
                throw new KeyNotFoundException("Hotel not found");
            
            return await _context.Bookings
                .Include(b => b.Room)
                .ThenInclude(r => r.Floor)
                .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .Where(b => b.Room.Floor.HotelId == hotelId && b.BookingStatus == BookingStatus.Active)
                .OrderBy(b => b.CheckInDate)
                .ToListAsync();
                
                
            
            
        }
    }
}