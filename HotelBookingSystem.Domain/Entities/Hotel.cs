using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class Hotel
    {
        public int HotelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DefaultBookingHours { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public ICollection<Floor> Floors { get; set; } = new List<Floor>();
    }
}