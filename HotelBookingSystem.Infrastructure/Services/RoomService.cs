using FluentValidation;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.Validators;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;

        public RoomService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomDto>> SearchAvailableRoomsAsync(int? hotelId, int? roomTypeId, DateTimeOffset checkIn, int durationHours)
        {
            if (durationHours <= 0) throw new ArgumentException("Duration must be positive");
            if (checkIn < DateTimeOffset.UtcNow.AddHours(-1)) throw new ArgumentException("Check-in cannot be in the past");

            var checkOut = checkIn.AddHours(durationHours);

            var query = _context.Rooms
                .Include(r => r.Floor).ThenInclude(f => f.Hotel)
                .Include(r => r.RoomType)
                .Include(r => r.RoomAssets).ThenInclude(ra => ra.Asset)
                .Where(r => r.IsAvailable && r.IsActive && r.Floor.Hotel.IsActive);

            if (hotelId.HasValue) query = query.Where(r => r.Floor.HotelId == hotelId.Value);
            if (roomTypeId.HasValue) query = query.Where(r => r.RoomTypeId == roomTypeId.Value);

            var rooms = await query.ToListAsync();
            var availableRooms = new List<RoomDto>();

            foreach (var room in rooms)
            {
                var hasOverlap = await _context.Bookings
                    .AnyAsync(b => b.RoomId == room.RoomId &&
                                  b.BookingStatus == BookingStatus.Active &&
                                  checkIn < b.CheckOutDate && checkOut > b.CheckInDate);

                if (!hasOverlap)
                {
                    availableRooms.Add(await MapToDtoAsync(room));
                }
            }

            return availableRooms;
        }

        public async Task<RoomDto> GetRoomByIdAsync(int roomId)
        {
            var room = await _context.Rooms
                .Include(r => r.Floor).ThenInclude(f => f.Hotel)
                .Include(r => r.RoomType)
                .Include(r => r.RoomAssets).ThenInclude(ra => ra.Asset)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null) throw new KeyNotFoundException($"Room with ID {roomId} not found");

            return await MapToDtoAsync(room);
        }

        public async Task<RoomDto> AddRoomAsync(CreateRoomDto dto)
        {
            var validator = new CreateRoomDtoValidator();
            var result = await validator.ValidateAsync(dto);
            if (!result.IsValid) throw new ValidationException(result.Errors);

            
            var floor = await _context.Floors
                .Include(f => f.Hotel)
                .FirstOrDefaultAsync(f => f.FloorId == dto.FloorId);
            
            if (floor == null) throw new KeyNotFoundException("Floor not found");

           
           string roomNumber = await GenerateNextRoomNumberAsync(dto.FloorId, floor.FloorNumber);
            
            
            var room = new Room
            {
                FloorId = dto.FloorId,
                RoomTypeId = dto.RoomTypeId,
                RoomNumber = roomNumber,
                DurationHoursOverride = dto.DurationHoursOverride,
                IsAvailable = true,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = dto.CreatedByUserId
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return await GetRoomByIdAsync(room.RoomId);
        }

        public async Task UpdateRoomAsync(UpdateRoomDto dto)
        {
            var validator = new UpdateRoomDtoValidator();
            var result = await validator.ValidateAsync(dto);
            if (!result.IsValid) throw new ValidationException(result.Errors);

            var room = await _context.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.RoomId == dto.RoomId);
            if (room == null) throw new KeyNotFoundException($"Room with ID {dto.RoomId} not found");

            var hasActiveBookings = room.Bookings.Any(b => b.BookingStatus == BookingStatus.Active);

            if (hasActiveBookings)
            {
                if (!dto.IsActive  && room.IsActive)
                {
                    throw new InvalidOperationException("Cannot deactivate a room that has active bookings.");
                }

                if (dto.IsAvailable  && !room.IsAvailable )
                {
                    throw new InvalidOperationException("Cannot mark room as available while it has active bookings.");
                }
            }

            room.RoomTypeId = dto.RoomTypeId;
            room.DurationHoursOverride = dto.DurationHoursOverride;
            room.IsAvailable = dto.IsAvailable;
            room.IsActive = dto.IsActive;
            room.CreatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteRoomAsync(int roomId)
        {
            var room = await _context.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null) throw new KeyNotFoundException($"Room with ID {roomId} not found");

            if (room.Bookings.Any(b => b.BookingStatus == BookingStatus.Active))
                throw new InvalidOperationException("Cannot delete room with active bookings");

            
            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
        }

        public async Task<RoomAvailabilityDto> CheckAvailabilityAsync(int roomId, DateTimeOffset checkIn, int durationHours)
        {
            var room = await _context.Rooms
                .Include(r => r.Bookings)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null) throw new KeyNotFoundException($"Room with ID {roomId} not found");

            if (!room.IsAvailable || !room.IsActive)
                return new RoomAvailabilityDto { IsAvailable = false, Reason = "Room is not available or inactive" };

            var checkOut = checkIn.AddHours(durationHours);
            var hasOverlap = room.Bookings.Any(b => 
                b.BookingStatus == BookingStatus.Active &&
                checkIn < b.CheckOutDate && checkOut > b.CheckInDate);

            if (hasOverlap)
            {
                var nextBooking = room.Bookings
                    .Where(b => b.CheckInDate > checkOut)
                    .OrderBy(b => b.CheckInDate)
                    .FirstOrDefault();

                return new RoomAvailabilityDto
                {
                    IsAvailable = false,
                    Reason = "Room has overlapping booking",
                    NextAvailable = nextBooking?.CheckInDate
                };
            }

            return new RoomAvailabilityDto { IsAvailable = true, Reason = string.Empty };
        }

        public async Task<List<RoomDto>> GetRoomsByHotelAsync(int hotelId)
        {
            var rooms = await _context.Rooms
                .Include(r => r.Floor).ThenInclude(f => f.Hotel)
                .Include(r => r.RoomType)
                .Include(r => r.RoomAssets).ThenInclude(ra => ra.Asset)
                .Where(r => r.Floor.HotelId == hotelId)
                .ToListAsync();

            return rooms.Select(room => MapToDtoAsync(room).Result).ToList();
        }

        public async Task<List<RoomDto>> GetRoomsByFloorAsync(int floorId)
        {
            var rooms = await _context.Rooms
                .Include(r => r.Floor).ThenInclude(f => f.Hotel)
                .Include(r => r.RoomType)
                .Include(r => r.RoomAssets).ThenInclude(ra => ra.Asset)
                .Where(r => r.FloorId == floorId)
                .ToListAsync();

            return rooms.Select(room => MapToDtoAsync(room).Result).ToList();
        }

        public async Task<int> GetDefaultHoursAsync(int roomId)
        {
            var room = await _context.Rooms
                .Include(r => r.Floor)
                    .ThenInclude(f => f.Hotel)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null)
                throw new KeyNotFoundException($"Room with ID {roomId} not found");

            // If the room has an override, use it; otherwise fall back to hotel default
            if (room.DurationHoursOverride.HasValue)
                return room.DurationHoursOverride.Value;

            if (room.Floor?.Hotel == null)
                throw new InvalidOperationException("Room does not have an associated hotel to obtain default hours.");

            return room.Floor.Hotel.DefaultBookingHours;
        }

        // Helper method to generate the next room number based on floor number
        
        private async Task<string> GenerateNextRoomNumberAsync(int floorId, int floorNumber)
        {
            // Room numbers are in the format: [FloorNumber][SequentialNumber]
            // e.g., Floor 2 -> 201, 202, 203, etc
            var prefix = floorNumber.ToString();
            
            // Get existing room numbers for the floor
            var existingNumbers = await _context.Rooms
                .Where(r => r.FloorId == floorId && r.RoomNumber.StartsWith(prefix))
                .Select(r => r.RoomNumber)
                .ToListAsync();
            
            // Determine the highest existing sequential number (e.g. for 202, 203, 205 the seq is 5)
            int maxSeq = 0;
            
            foreach (var rn in existingNumbers)
            {
                if (!int.TryParse(rn, out var numeric)) continue;

                
                var seq = numeric - floorNumber * 100;
                if (seq > maxSeq) maxSeq = seq;
            }
            // Next sequential number
            var nextSeq = maxSeq + 1;
            var nextNumber = floorNumber * 100 + nextSeq;

            return nextNumber.ToString();
        }
        
        
        
        private async Task<RoomDto> MapToDtoAsync(Room room)
        {
            return new RoomDto
            {
                RoomId = room.RoomId,
                FloorId = room.FloorId,
                FloorNumber = room.Floor.FloorNumber,
                HotelId = room.Floor.HotelId,
                HotelName = room.Floor.Hotel.Name,
                RoomTypeId = room.RoomTypeId,
                RoomTypeName = room.RoomType.TypeName,
                BasePrice = room.RoomType.BasePrice,
                RoomNumber = room.RoomNumber,
                DurationHoursOverride = room.DurationHoursOverride,
                IsAvailable = room.IsAvailable,
                IsActive = room.IsActive,
                Assets = room.RoomAssets?.Select(ra => new RoomAssetDto
                {
                    RoomAssetId = ra.RoomAssetId,
                    AssetId = ra.AssetId,
                    AssetName = ra.Asset.AssetName,
                    AssetStatus = ra.AssetStatus,
                    LastMaintenanceDate = ra.LastMaintenanceDate
                }).ToList() ?? new List<RoomAssetDto>()
            };
        }
    }
}
