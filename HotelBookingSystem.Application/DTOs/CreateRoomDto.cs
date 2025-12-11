using System.Collections.Generic;

namespace HotelBookingSystem.Application.DTOs
{
    public class CreateRoomDto
    {
        public int FloorId { get; set; }
        public int RoomTypeId { get; set; }
        public int? DurationHoursOverride { get; set; }
        
        public int CreatedByUserId { get; set; }
        
        
        
    }
}