// csharp
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.Validators;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class HotelService : IHotelService
    {
        private readonly AppDbContext _dbContext;

        public HotelService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        
        public async Task<List<HotelDto>> GetAllHotelsAsync()
        {
            
            var cFloors = await _dbContext.Floors
                .AsNoTracking()
                .Select(f => new FloorDto
                {
                    FloorId = f.FloorId,
                    HotelId = f.HotelId,
                    FloorNumber = f.FloorNumber,
                    Description = f.Description,
                    HotelName = f.Hotel.Name,
                    
                })
                .ToListAsync();
            
            return await _dbContext.Hotels
                .Where(h => h.IsActive)
                .AsNoTracking()
                .Select(h => new HotelDto
                {
                    HotelId = h.HotelId,
                    Name = h.Name,
                    Address = h.Address,
                    ContactPhone = h.ContactPhone,
                    Email = h.Email,
                    DefaultBookingHours = h.DefaultBookingHours,
                    IsActive = h.IsActive,
                    Floors =  h.Floors
                        .Select(f => new FloorDto
                        {
                            FloorId = f.FloorId,
                            HotelId = f.HotelId,
                            FloorNumber = f.FloorNumber,
                            Description = f.Description,
                            HotelName = h.Name,
                        })
                        .ToList()
                    
                })
                .ToListAsync();
        }

        
        public async Task<List<HotelDto>> GetAllHotelsDtoAsync()
        {
            return await _dbContext.Hotels
                .Where(h => h.IsActive)
                .AsNoTracking()
                .Select(h => new HotelDto
                {
                    HotelId = h.HotelId,
                    Name = h.Name,
                    Address = h.Address,
                    ContactPhone = h.ContactPhone,
                    Email = h.Email,
                    DefaultBookingHours = h.DefaultBookingHours,
                    IsActive = h.IsActive
                })
                .ToListAsync();
        }

        
        public async Task<Hotel?> GetHotelByIdAsync(int id)
        {
            return await _dbContext.Hotels
                .Include(h => h.Floors)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == id);
        }

        public async Task<HotelDto> AddHotelAsync(CreateHotelDto createDto)
        {
            if (createDto == null)
                throw new ArgumentNullException(nameof(createDto));

            var hotel = new Hotel
            {
                Name = createDto.Name,
                Address = createDto.Address,
                ContactPhone = createDto.ContactPhone,
                Email = createDto.Email,
                DefaultBookingHours = createDto.DefaultBookingHours,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = createDto.CreatedBy
            };

            HotelValidator.Validate(hotel);

            var name = hotel.Name.Trim();
            var exists = await _dbContext.Hotels
                .AnyAsync(h => h.Name.ToLower() == name.ToLower());
            if (exists)
                throw new InvalidOperationException("A hotel with the same name already exists.");

            hotel.Name = name;

            _dbContext.Hotels.Add(hotel);
            await _dbContext.SaveChangesAsync();

            return new HotelDto
            {
                HotelId = hotel.HotelId,
                Name = hotel.Name,
                Address = hotel.Address,
                ContactPhone = hotel.ContactPhone,
                Email = hotel.Email,
                DefaultBookingHours = hotel.DefaultBookingHours,
                IsActive = hotel.IsActive,
                Floors = new List<FloorDto>()
            };
        }

        public async Task UpdateHotelAsync(UpdateHotelDto updateDto)
        {
            if (updateDto.HotelId <= 0)
                throw new ArgumentException("Invalid hotel ID.");

            HotelUpdateValidator.Validate(updateDto);

            var existingHotel = await _dbContext.Hotels
                .Include(h => h.Floors)
                .ThenInclude(f => f.Rooms)
                .ThenInclude(r => r.Bookings)
                .FirstOrDefaultAsync(h => h.HotelId == updateDto.HotelId);
            if (existingHotel == null)
                throw new KeyNotFoundException("Hotel not found.");

            var newName = updateDto.Name.Trim();
            var duplicated = await _dbContext.Hotels
                .AnyAsync(h => h.HotelId != updateDto.HotelId && h.Name.ToLower() == newName.ToLower());
            if (duplicated)
                throw new InvalidOperationException("A hotel with the same name already exists.");

            
            if (updateDto.IsActive == false && existingHotel.IsActive)
            {
                var hasActiveBookings = existingHotel.Floors
                    .SelectMany(f => f.Rooms)
                    .SelectMany(r => r.Bookings)
                    .Any(b => b.BookingStatus == HotelBookingSystem.Domain.Enums.BookingStatus.Active);

                if (hasActiveBookings)
                {
                    throw new InvalidOperationException("Cannot deactivate a hotel that has active bookings.");
                }
            }

            existingHotel.Name = newName;
            existingHotel.Address = updateDto.Address;
            existingHotel.ContactPhone = updateDto.ContactPhone;
            existingHotel.Email = updateDto.Email;
            existingHotel.DefaultBookingHours = updateDto.DefaultBookingHours;
            existingHotel.IsActive = updateDto.IsActive;

            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteHotelAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid hotel ID.");

            
            var existingHotel = await _dbContext.Hotels
                .Include(h => h.Floors)
                    .ThenInclude(f => f.Rooms)
                        .ThenInclude(r => r.Bookings)
                .FirstOrDefaultAsync(h => h.HotelId == id);

            if (existingHotel == null)
                throw new KeyNotFoundException("Hotel not found.");

            
            var hasActiveBookings = existingHotel.Floors
                .SelectMany(f => f.Rooms)
                .SelectMany(r => r.Bookings)
                .Any(b => b.BookingStatus == HotelBookingSystem.Domain.Enums.BookingStatus.Active);

            if (hasActiveBookings)
                throw new InvalidOperationException("Cannot delete a hotel that has active bookings.");

            
            _dbContext.Hotels.Remove(existingHotel);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<int> GetDefaultBookingHoursAsync(int ?hotelId)
        {
            if(hotelId == null)
                throw new ArgumentNullException(nameof(hotelId), "Hotel ID cannot be null.");
            
            if (hotelId <= 0)
                throw new ArgumentException("Invalid hotel ID.", nameof(hotelId));

            var hotel = await _dbContext.Hotels
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HotelId == hotelId);

            if (hotel == null)
                throw new KeyNotFoundException($"Hotel with ID {hotelId} not found.");

            return hotel.DefaultBookingHours;
        }
    }
}
