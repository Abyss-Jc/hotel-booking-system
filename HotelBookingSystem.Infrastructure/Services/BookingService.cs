using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.DTOs;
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

        private static BookingDto MapToDto(Booking b) => new BookingDto
        {
            BookingId = b.BookingId,
            BookingCode = b.BookingCode,
            UserId = b.UserId,
            RoomId = b.RoomId,
            RoomNumber = b.Room?.RoomNumber,
            HotelId = b.Room?.Floor?.Hotel?.HotelId ?? 0,
            HotelName = b.Room?.Floor?.Hotel?.Name,
            FoodOptionId = b.FoodOptionId,
            FoodOptionName = b.FoodOption?.OptionName,
            CheckInDate = b.CheckInDate,
            CheckOutDate = b.CheckOutDate,
            DurationHours = b.DurationHours,
            BookingStatus = b.BookingStatus
        };

        public async Task<BookingDto> CreateBookingAsync(int roomId, int userId, DateTimeOffset checkIn, int durationHours,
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
                    .Include(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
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

                // cargar relaciones mínimas para DTO
                await _context.Entry(booking).Reference(b => b.FoodOption).LoadAsync();
                await _context.Entry(booking).Reference(b => b.Room).LoadAsync();
                if (booking.Room != null)
                {
                    await _context.Entry(booking.Room).Reference(r => r.Floor).LoadAsync();
                    if (booking.Room.Floor != null)
                        await _context.Entry(booking.Room.Floor).Reference(f => f.Hotel).LoadAsync();
                }

                await transaction.CommitAsync();
                return MapToDto(booking);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<BookingDto>> GetBookingsByUserAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .Where(b => b.UserId == userId && b.BookingStatus != BookingStatus.Cancelled)
                .OrderByDescending(b => b.CreatedAt)
                .Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    BookingCode = b.BookingCode,
                    UserId = b.UserId,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.RoomNumber,
                    HotelId = b.Room.Floor.Hotel.HotelId,
                    HotelName = b.Room.Floor.Hotel.Name,
                    FoodOptionId = b.FoodOptionId,
                    FoodOptionName = b.FoodOption != null ? b.FoodOption.OptionName : null,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    DurationHours = b.DurationHours,
                    BookingStatus = b.BookingStatus
                })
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

            if (booking.Room != null)
            {
                booking.Room.IsAvailable = true;
            }
            else
            {
                
                var room = await _context.Rooms.FirstOrDefaultAsync(r => r.RoomId == booking.RoomId);
                if (room != null)
                {
                    room.IsAvailable = true;
                }
            }


            await _context.SaveChangesAsync();
        }

        public async Task<BookingDto> GetBookingByCodeAsync(string bookingCode)
        {
            var booking = await _context.Bookings
                .Include(b => b.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found");

            return MapToDto(booking);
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

        public async Task<List<BookingDto>> GetActiveBookingsByHotel(int hotelId)
        {
            if (!await _context.Hotels.AnyAsync(h => h.HotelId == hotelId))
                throw new KeyNotFoundException("Hotel not found");

            return await _context.Bookings
                .Include(b => b.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .Where(b => b.Room.Floor.HotelId == hotelId && b.BookingStatus == BookingStatus.Active)
                .OrderBy(b => b.CheckInDate)
                .Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    BookingCode = b.BookingCode,
                    UserId = b.UserId,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.RoomNumber,
                    HotelId = b.Room.Floor.Hotel.HotelId,
                    HotelName = b.Room.Floor.Hotel.Name,
                    FoodOptionId = b.FoodOptionId,
                    FoodOptionName = b.FoodOption != null ? b.FoodOption.OptionName : null,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    DurationHours = b.DurationHours,
                    BookingStatus = b.BookingStatus
                })
                .ToListAsync();
        }

        public async Task<List<BookingDto>> GetBookingsByStatusAndHotelAsync(int hotelId, BookingStatus status)
        {
            if (!await _context.Hotels.AnyAsync(h => h.HotelId == hotelId))
                throw new KeyNotFoundException("Hotel not found");

            return await _context.Bookings
                .Include(b => b.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .Where(b => b.Room.Floor.HotelId == hotelId && b.BookingStatus == status)
                .OrderBy(b => b.CheckInDate)
                .Select(b => new BookingDto
                {
                    BookingId = b.BookingId,
                    BookingCode = b.BookingCode,
                    UserId = b.UserId,
                    RoomId = b.RoomId,
                    RoomNumber = b.Room.RoomNumber,
                    HotelId = b.Room.Floor.Hotel.HotelId,
                    HotelName = b.Room.Floor.Hotel.Name,
                    FoodOptionId = b.FoodOptionId,
                    FoodOptionName = b.FoodOption != null ? b.FoodOption.OptionName : null,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    DurationHours = b.DurationHours,
                    BookingStatus = b.BookingStatus
                })
                .ToListAsync();
        }

        
        public async Task<BookingDto> UpdateBookingAsync(UpdateBookingDto updateDto)
        {
            if (updateDto == null)
                throw new ArgumentNullException(nameof(updateDto));

            var booking = await _context.Bookings
                .Include(b => b.Room)
                    .ThenInclude(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
                .Include(b => b.FoodOption)
                .FirstOrDefaultAsync(b => b.BookingId == updateDto.BookingId);

            if (booking == null)
                throw new KeyNotFoundException("Booking not found");

            // Determine effective values for room and duration
            var effectiveRoomId = booking.RoomId;
            if (updateDto.RoomId.HasValue && updateDto.RoomId.Value != booking.RoomId)
            {
                effectiveRoomId = updateDto.RoomId.Value;
            }

            var effectiveDuration = booking.DurationHours;
            if (updateDto.DurationHours.HasValue)
            {
                if (updateDto.DurationHours.Value <= 0)
                    throw new ArgumentException("Duration must be positive");

                effectiveDuration = updateDto.DurationHours.Value;
            }

            // Calculate new check-in and check-out dates based on effective values
            var newCheckIn = booking.CheckInDate;
            var newCheckOut = newCheckIn.AddHours(effectiveDuration);

            // Avoid past dates
            if (newCheckOut < DateTimeOffset.UtcNow.AddHours(-1))
                throw new ArgumentException("Check-out cannot be in the past");

            // Validate date overlap only if room or duration changed
            if (effectiveRoomId != booking.RoomId || effectiveDuration != booking.DurationHours)
            {
                var hasOverlap = await _context.Bookings
                    .Where(b => b.RoomId == effectiveRoomId
                                && b.BookingStatus == BookingStatus.Active
                                && b.BookingId != booking.BookingId)
                    .AnyAsync(b => newCheckIn < b.CheckOutDate && newCheckOut > b.CheckInDate);

                if (hasOverlap)
                    throw new InvalidOperationException("Room is not available for the selected dates");
            }

            //Room change
            if (updateDto.RoomId.HasValue && updateDto.RoomId.Value != booking.RoomId)
            {
                var newRoom = await _context.Rooms
                    .Include(r => r.Bookings)
                    .Include(r => r.Floor)
                        .ThenInclude(f => f.Hotel)
                    .FirstOrDefaultAsync(r => r.RoomId == updateDto.RoomId.Value);

                if (newRoom == null)
                    throw new KeyNotFoundException("Room not found");

                if (!newRoom.IsAvailable)
                    throw new InvalidOperationException("Room is not available");

                booking.RoomId = newRoom.RoomId;
            }

            // Duration change
            if (updateDto.DurationHours.HasValue)
            {
                booking.DurationHours = updateDto.DurationHours.Value;
                booking.CheckOutDate = booking.CheckInDate.AddHours(booking.DurationHours);
            }

            // Food option change
            if (updateDto.FoodOptionId.HasValue)
            {
                var foodOption = await _context.FoodOptions.FindAsync(updateDto.FoodOptionId.Value);
                if (foodOption == null)
                    throw new KeyNotFoundException("Food option not found");

                booking.FoodOptionId = updateDto.FoodOptionId.Value;
            }

            // Status change
            if (updateDto.Status.HasValue && updateDto.Status.Value != booking.BookingStatus)
            {
                // Reuse cancellation and completion logic
                if (updateDto.Status.Value == BookingStatus.Cancelled && booking.BookingStatus == BookingStatus.Cancelled)
                    throw new InvalidOperationException("Booking is already cancelled");

                if (updateDto.Status.Value == BookingStatus.Completed && booking.BookingStatus != BookingStatus.Active)
                    throw new InvalidOperationException("Only active bookings can be completed");

                booking.BookingStatus = updateDto.Status.Value;
            }

            await _context.SaveChangesAsync();

            // Reload relations for DTO
            await _context.Entry(booking).Reference(b => b.Room).LoadAsync();
            if (booking.Room != null)
            {
                await _context.Entry(booking.Room).Reference(r => r.Floor).LoadAsync();
                if (booking.Room.Floor != null)
                    await _context.Entry(booking.Room.Floor).Reference(f => f.Hotel).LoadAsync();
            }

            if (booking.FoodOptionId != null)
            {
                await _context.Entry(booking).Reference(b => b.FoodOption).LoadAsync();
            }

            return MapToDto(booking);
        }
    }
}

