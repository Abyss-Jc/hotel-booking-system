using System;
using System.Collections.Generic;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Domain.Entities
{
    public class Booking
    {
        public int BookingId { get; set; }
        public string BookingCode { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTimeOffset CheckInDate { get; set; }
        public int DurationHours { get; set; }
        public DateTimeOffset CheckOutDate { get; set; } // Computed en BD o en app
        public BookingStatus BookingStatus { get; set; } // Enum
        public int FoodOptionId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public User User { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public FoodOption FoodOption { get; set; } = null!;
        public ICollection<FoodOrder> FoodOrders { get; set; } = new List<FoodOrder>();
    }
}