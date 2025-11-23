using System;

namespace HotelBookingSystem.Application.DTOs
{
    public class RoomAvailabilityDto
    {
        public bool IsAvailable { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTimeOffset? NextAvailable { get; set; }
    }
}