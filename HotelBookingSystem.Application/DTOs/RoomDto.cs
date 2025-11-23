using System.Collections.Generic;

namespace HotelBookingSystem.Application.DTOs
{
    public class RoomDto
    {
        public int RoomId { get; set; }
        public int FloorId { get; set; }
        public string FloorDescription { get; set; } = string.Empty;
        public int HotelId { get; set; }
        public string HotelName { get; set; } = string.Empty;
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int? DurationHoursOverride { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsActive { get; set; }
        public List<RoomAssetDto> Assets { get; set; } = new List<RoomAssetDto>();
    }
}