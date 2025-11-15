using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class FoodOption
    {
        public int FoodOptionId { get; set; }
        public string OptionName { get; set; } = string.Empty; // "Unlimited", "Limited5", "Limited10"
        public int? MealLimit { get; set; } // NULL = Unlimited
        public decimal Price { get; set; }
        
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}