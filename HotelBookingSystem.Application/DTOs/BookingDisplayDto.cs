using System;

namespace HotelBookingSystem.Application.DTOs
{
    public class BookingDisplayDto
    {
        public string BookingCode { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public string RoomTypeName { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public string FoodOptionName { get; set; } = string.Empty;
        public DateTimeOffset CheckInDate { get; set; }
        public DateTimeOffset CheckOutDate { get; set; }
        
        
    }
}