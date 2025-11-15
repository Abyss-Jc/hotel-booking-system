using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class RoomType
    {
        public int RoomTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty; // "Standard", "Suite", "Deluxe"
        public string Description { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public int MaxOccupancy { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}