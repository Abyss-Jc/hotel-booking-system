using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class Floor
    {
        public int FloorId { get; set; }
        public int HotelId { get; set; }
        public int FloorNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public int CreatedBy { get; set; }

        public Hotel Hotel { get; set; } = null!;
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}