using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services;

public class RoomTypeService : IRoomTypeService
{
    private readonly AppDbContext _context;
    
    public RoomTypeService(AppDbContext context) => _context = context;

    public async Task<List<RoomTypeDto>> GetAllRoomTypesAsync()
    {
        return await _context.RoomTypes
            .Where(rt => rt.IsActive)
            .Select(rt => new RoomTypeDto
            {
                
                RoomTypeId = rt.RoomTypeId,
                TypeName = rt.TypeName,
                Description = rt.Description,
                BasePrice = rt.BasePrice,
                MaxOccupancy = rt.MaxOccupancy,
                IsActive = rt.IsActive,

            })
            .ToListAsync();
    }
    
    public async Task<RoomTypeDto?> GetRoomTypeByNameAsync(string typeName)
    {
        typeName = typeName.Trim();

        return await _context.RoomTypes
            .Where(rt => rt.IsActive && rt.TypeName == typeName)
            .Select(rt => new RoomTypeDto
            {
                RoomTypeId = rt.RoomTypeId,
                TypeName = rt.TypeName,
                Description = rt.Description,
                BasePrice = rt.BasePrice,
                MaxOccupancy = rt.MaxOccupancy,
                IsActive = rt.IsActive,
                CreatedAt = rt.CreatedAt,
                CreatedBy = rt.CreatedBy
            })
            .FirstOrDefaultAsync();
    }
}