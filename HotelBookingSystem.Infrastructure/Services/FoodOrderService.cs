using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Application.Validators;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CreateFoodOrderDto = HotelBookingSystem.Application.CreateFoodOrderDto;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class FoodOrderService : IFoodOrderService
    {
        
        private readonly AppDbContext _context;

        public FoodOrderService(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<FoodOrderDto> CreateFoodOrderAsync(CreateFoodOrderDto dto)
        {
            var validator = new CreateFoodOrderDtoValidator();
            var result = validator.Validate(dto);
            if (!result.IsValid)
                throw new ValidationException(result.Errors);

            
            await using var transaction =await _context.Database.BeginTransactionAsync();

            try
            {
                var booking = await _context.Bookings
                    .Include(b => b.FoodOption)
                    .FirstOrDefaultAsync(b => b.BookingId == dto.BookingId);

                if (booking == null)
                    throw new KeyNotFoundException("Booking not found");

                if (booking.BookingStatus != BookingStatus.Active)
                {
                    throw new InvalidOperationException("Cannot place order for inactive booking");
                }

                var foodOption = booking.FoodOption;
                if (foodOption == null)
                    throw new InvalidOperationException("No food option associated with booking");

                var existingOrdersCount = await _context.FoodOrders
                    .CountAsync(fo => fo.BookingId == dto.BookingId);
                if (foodOption.MealLimit.HasValue && existingOrdersCount >= foodOption.MealLimit.Value)
                {
                    throw new InvalidOperationException("Meal limit exceeded for this booking");
                }

                int? mealNumber = foodOption.MealLimit.HasValue ? existingOrdersCount + 1 : null;

                var foodOrder = new FoodOrder
                {
                    BookingId = dto.BookingId,
                    ItemName = dto.ItemName,
                    Quantity = dto.Quantity,
                    UnitPrice = dto.UnitPrice,
                    OrderTime = DateTimeOffset.UtcNow,
                    MealNumber = mealNumber
                };

                _context.FoodOrders.Add(foodOrder);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                
                return new FoodOrderDto
                {
                    FoodOrderId = foodOrder.FoodOrderId,
                    BookingId = foodOrder.BookingId,
                    ItemName = foodOrder.ItemName,
                    Quantity = foodOrder.Quantity,
                    UnitPrice = foodOrder.UnitPrice,
                    OrderTime = foodOrder.OrderTime,
                    MealNumber = foodOrder.MealNumber
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        
        public async Task<List<FoodOrderDto>> GetOrdersByBookingAsync(int bookingId)
        {
            return await _context.FoodOrders
                .Where(fo => fo.BookingId == bookingId)
                .Select(fo => new FoodOrderDto
                {
                    FoodOrderId = fo.FoodOrderId,
                    BookingId = fo.BookingId,
                    ItemName = fo.ItemName,
                    Quantity = fo.Quantity,
                    UnitPrice = fo.UnitPrice,
                    OrderTime = fo.OrderTime,
                    MealNumber = fo.MealNumber
                })
                .OrderBy(fo => fo.OrderTime)
                .ToListAsync();
        }

        public async Task<int> GetRemainingMealsAsync(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.FoodOption)
                .Include(b => b.FoodOrders)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking?.FoodOption?.MealLimit == null)
                return int.MaxValue; // Ilimitado

            var remaining = booking.FoodOption.MealLimit.Value - booking.FoodOrders.Count;
            return Math.Max(0, remaining);
        }

        public async Task CancelOrderAsync(int foodOrderId)
        {
            var order = await _context.FoodOrders.FindAsync(foodOrderId);
            if (order == null) throw new KeyNotFoundException("Food order not found");

            
            if (order.OrderTime < DateTimeOffset.UtcNow.AddMinutes(-4))
                throw new InvalidOperationException("Cannot cancel order after 4 minutes");

            _context.FoodOrders.Remove(order);
            await _context.SaveChangesAsync();
        }
        
        
    }
}