using System;

namespace HotelBookingSystem.Application.DTOs
{
    public class FoodOrderDto
    {

        public int FoodOrderId {get ; set; }
        public int BookingId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTimeOffset OrderTime { get; set; }
        public int? MealNumber { get; set; }
    }
    
    
}