using System;

namespace HotelBookingSystem.Application.DTOs
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public string BookingCode { get; set; } = string.Empty;
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public int HotelId { get; set; }
        public string? HotelName { get; set; }
        public int? FoodOptionId { get; set; }
        public string? FoodOptionName { get; set; }
        public DateTimeOffset CheckInDate { get; set; }
        public DateTimeOffset CheckOutDate { get; set; }
        public int DurationHours { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
    }
}
