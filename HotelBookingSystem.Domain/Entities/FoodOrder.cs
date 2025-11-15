using System;

namespace HotelBookingSystem.Domain.Entities
{
    public class FoodOrder
    {
        public int FoodOrderId { get; set; }
        public int BookingId { get; set; }
        public string ItemName { get; set; } = string.Empty; // "Breakfast Buffet"
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTimeOffset OrderTime { get; set; }
        public int? MealNumber { get; set; } // 1,2,3... for limited plan

        public Booking Booking { get; set; } = null!;
    }
}