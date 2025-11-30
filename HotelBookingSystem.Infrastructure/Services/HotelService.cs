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

        public async Task AddHotelAsync(Hotel hotel)
        {
            HotelValidator.Validate(hotel);

            
            var name = hotel.Name.Trim();
            var exists = await _dbContext.Hotels
                .AnyAsync(h => h.Name.ToLower() == name.ToLower());
            if (exists)
                throw new InvalidOperationException("A hotel with the same name already exists.");

            hotel.Name = name;
            hotel.IsActive = true;
            hotel.CreatedAt = DateTimeOffset.UtcNow;

            _dbContext.Hotels.Add(hotel);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateHotelAsync(Hotel hotel)
        {
            if (hotel.HotelId <= 0)
                throw new ArgumentException("Invalid hotel ID.");

            HotelValidator.Validate(hotel);

            var existingHotel = await _dbContext.Hotels.FindAsync(hotel.HotelId);
            if (existingHotel == null)
                throw new KeyNotFoundException("Hotel not found.");

            var newName = hotel.Name.Trim();
            var duplicated = await _dbContext.Hotels
                .AnyAsync(h => h.HotelId != hotel.HotelId && h.Name.ToLower() == newName.ToLower());
            if (duplicated)
                throw new InvalidOperationException("A hotel with the same name already exists.");

            existingHotel.Name = newName;
            existingHotel.Address = hotel.Address;
            existingHotel.ContactPhone = hotel.ContactPhone;
            existingHotel.Email = hotel.Email;
            existingHotel.DefaultBookingHours = hotel.DefaultBookingHours;
            

            
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteHotelAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid hotel ID.");

            var existingHotel = await _dbContext.Hotels.FindAsync(id);
            if (existingHotel == null)
                throw new KeyNotFoundException("Hotel not found.");

            if (!existingHotel.IsActive)
                return; // ya está inactivo

            existingHotel.IsActive = false;
            

            await _dbContext.SaveChangesAsync();
        }
    }
}
