using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class Room
    {
        public int RoomId { get; set; }
        public int FloorId { get; set; }
        public int RoomTypeId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int? DurationHoursOverride { get; set; } // NULL uses Hotel.DefaultBookingHours
        public bool IsAvailable { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public Floor Floor { get; set; } = null!;
        public RoomType RoomType { get; set; } = null!;
        public ICollection<RoomAsset> RoomAssets { get; set; } = new List<RoomAsset>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}