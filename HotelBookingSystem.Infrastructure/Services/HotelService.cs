
using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.Validators;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;



namespace HotelBookingSystem.Infrastructure.Services;

public class HotelService : IHotelService
{
    private readonly AppDbContext _dbContext;
    public HotelService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<List<Hotel>> GetAllHotelsAsync()
    {
        return await _dbContext.Hotels
            .Include(h => h.Floors)
            .Where(h => h.IsActive)
            .ToListAsync();
    }
    
    public async Task<List<HotelDto>> GetAllHotelsDtoAsync()
    {
        var hotels = await _dbContext.Hotels
            .Where(h => h.IsActive)
            .ToListAsync();
        
        return hotels.Select(ToDto).ToList();
    }
    
    public async Task<Hotel?> GetHotelByIdAsync(int id)
    {
        return await _dbContext.Hotels
            .Include(h => h.Floors)
            .FirstOrDefaultAsync(h => h.HotelId == id);
    }
    
    public async Task AddHotelAsync(Hotel hotel)
    {
        HotelValidator.Validate(hotel);

        if (await _dbContext.Hotels.AnyAsync(h => h.Name == hotel.Name))
        {
            throw new InvalidOperationException("A hotel with the same name already exists.");
        }
        
        hotel.IsActive = true;
        hotel.CreatedAt = DateTimeOffset.UtcNow;
        
        _dbContext.Hotels.Add(hotel);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateHotelAsync(Hotel hotel)
    {
        if(hotel.HotelId <= 0)
        {
            throw new ArgumentException("Invalid hotel ID.");
        }
        
        var existingHotel = await _dbContext.Hotels.FindAsync(hotel.HotelId);
        if (existingHotel == null)
        {
            throw new KeyNotFoundException("Hotel not found.");
        }
        
        existingHotel.Name = hotel.Name;
        existingHotel.Address = hotel.Address;
        existingHotel.ContactPhone = hotel.ContactPhone;
        existingHotel.Email = hotel.Email;
        existingHotel.DefaultBookingHours = hotel.DefaultBookingHours;
            
            
        _dbContext.Hotels.Update(existingHotel);
        await _dbContext.SaveChangesAsync();

    }

    public async Task DeleteHotelAsync(int id)
    {
        var existingHotel = await _dbContext.Hotels.FindAsync(id);
        if (existingHotel == null)
        {
            throw new KeyNotFoundException("Hotel not found.");
        }
        
        existingHotel.IsActive = false;
        _dbContext.Hotels.Update(existingHotel);
        await _dbContext.SaveChangesAsync();
    }
    
    private static HotelDto ToDto(Hotel entity)
    {
        return new HotelDto
        {
            HotelId = entity.HotelId,
            Name = entity.Name,
            Address = entity.Address,
            ContactPhone = entity.ContactPhone,
            Email = entity.Email,
            DefaultBookingHours = entity.DefaultBookingHours,
            IsActive = entity.IsActive
        };
    }


}