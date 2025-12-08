// HotelBookingSystem.Infrastructure/Services/FloorService.cs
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
    public class FloorService : IFloorService
    {
        private readonly AppDbContext _context;

        public FloorService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FloorDto>> GetFloorsByHotelAsync(int hotelId)
        {
            return await _context.Floors
                .Include(f => f.Hotel)
                .Where(f => f.HotelId == hotelId)
                .Select(f => new FloorDto
                {
                    FloorId = f.FloorId,
                    HotelId = f.HotelId,
                    FloorNumber = f.FloorNumber,
                    Description = f.Description,
                    HotelName = f.Hotel.Name
                })
                .OrderBy(f => f.FloorNumber)
                .ToListAsync();
        }

        public async Task<FloorDto> GetFloorByIdAsync(int id)
        {
            var floor = await _context.Floors
                .Include(f => f.Hotel)
                .FirstOrDefaultAsync(f => f.FloorId == id);

            if (floor == null) throw new KeyNotFoundException("Floor not found");

            return new FloorDto
            {
                FloorId = floor.FloorId,
                HotelId = floor.HotelId,
                FloorNumber = floor.FloorNumber,
                Description = floor.Description,
                HotelName = floor.Hotel.Name
            };
        }

        public async Task<FloorDto> AddFloorAsync(int hotelId, string description)
        {
            
            int floorNumber = (await _context.Floors.CountAsync(f => f.HotelId == hotelId)) + 1;
            
            var floor = new Floor
            {
                HotelId = hotelId,
                FloorNumber = floorNumber,
                Description = description,
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = 1 
            };

            _context.Floors.Add(floor);
            await _context.SaveChangesAsync();

            var hotel = await _context.Hotels.FindAsync(hotelId);
            return new FloorDto
            {
                FloorId = floor.FloorId,
                HotelId = floor.HotelId,
                FloorNumber = floor.FloorNumber,
                Description = floor.Description,
                HotelName = hotel!.Name
            };
        }

        public async Task UpdateFloorAsync(UpdateFloorDto updateDto)
        {
            if (updateDto.FloorId <= 0)
                throw new ArgumentException("Invalid floor ID.");

            FloorUpdateValidator.Validate(updateDto);

            var floor = await _context.Floors.FindAsync(updateDto.FloorId);
            if (floor == null) throw new KeyNotFoundException("Floor not found");


            floor.Description = updateDto.Description;
            floor.CreatedAt = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteFloorAsync(int id)
        {
            var floor = await _context.Floors
                .Include(f => f.Rooms)
                .FirstOrDefaultAsync(f => f.FloorId == id);

            if (floor == null) throw new KeyNotFoundException("Floor not found");

            
            var hotelId = floor.HotelId;
            var floorNumber = floor.FloorNumber;

            var hasHigherFloors = await _context.Floors
                .AnyAsync(f => f.HotelId == hotelId && f.FloorNumber > floorNumber);

            if (hasHigherFloors)
                throw new InvalidOperationException("Cannot delete this floor because there are higher-numbered floors in the same hotel");

            if (floor.Rooms.Any())
                throw new InvalidOperationException("Cannot delete floor with rooms");

            _context.Floors.Remove(floor);
            await _context.SaveChangesAsync();
        }
    }
}