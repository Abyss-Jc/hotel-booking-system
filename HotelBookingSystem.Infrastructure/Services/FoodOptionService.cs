using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class FoodOptionService : IFoodOptionService
    {
        private readonly AppDbContext _context;

        public FoodOptionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FoodOptionDto>> GetAllAsync()
        {
            return await _context.FoodOptions
                .OrderBy(fo => fo.Price)
                .Select(fo => new FoodOptionDto
                {
                    FoodOptionId = fo.FoodOptionId,
                    OptionName = fo.OptionName,
                    MealLimit = fo.MealLimit,
                    Price = fo.Price
                })
                .ToListAsync();
        }

        public async Task<FoodOptionDto> GetByIdAsync(int foodOptionId)
        {
            var fo = await _context.FoodOptions.FindAsync(foodOptionId);
            if (fo == null)
                throw new KeyNotFoundException("Food option not found");

            return new FoodOptionDto
            {
                FoodOptionId = fo.FoodOptionId,
                OptionName = fo.OptionName,
                MealLimit = fo.MealLimit,
                Price = fo.Price
            };
        }

        public async Task<FoodOptionDto> AddAsync(FoodOptionDto dto)
        {
            // Validaciones simples
            if (string.IsNullOrWhiteSpace(dto.OptionName))
                throw new ArgumentException("OptionName is required");
            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative");
            if (dto.MealLimit.HasValue && dto.MealLimit.Value < 0)
                throw new ArgumentException("MealLimit cannot be negative");

            var entity = new FoodOption
            {
                OptionName = dto.OptionName.Trim(),
                MealLimit = dto.MealLimit,
                Price = dto.Price
            };

            _context.FoodOptions.Add(entity);
            await _context.SaveChangesAsync();

            return new FoodOptionDto
            {
                FoodOptionId = entity.FoodOptionId,
                OptionName = entity.OptionName,
                MealLimit = entity.MealLimit,
                Price = entity.Price
            };
        }

        public async Task UpdateAsync(int foodOptionId, FoodOptionDto dto)
        {
            var entity = await _context.FoodOptions.FindAsync(foodOptionId);
            if (entity == null)
                throw new KeyNotFoundException("Food option not found");

            if (string.IsNullOrWhiteSpace(dto.OptionName))
                throw new ArgumentException("OptionName is required");
            if (dto.Price < 0)
                throw new ArgumentException("Price cannot be negative");
            if (dto.MealLimit.HasValue && dto.MealLimit.Value < 0)
                throw new ArgumentException("MealLimit cannot be negative");

            // Evitar cambiar el ID
            entity.OptionName = dto.OptionName.Trim();
            entity.MealLimit = dto.MealLimit;
            entity.Price = dto.Price;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int foodOptionId)
        {
            var entity = await _context.FoodOptions
                .Include(fo => fo.Bookings)
                .FirstOrDefaultAsync(fo => fo.FoodOptionId == foodOptionId);

            if (entity == null)
                throw new KeyNotFoundException("Food option not found");

            // No permitir borrar si está referenciada por reservas
            if (entity.Bookings.Any())
                throw new InvalidOperationException("Cannot delete a food option linked to existing bookings");

            _context.FoodOptions.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}