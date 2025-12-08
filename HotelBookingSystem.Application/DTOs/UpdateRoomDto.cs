namespace HotelBookingSystem.Application.DTOs
{
    public class UpdateRoomDto
    {
        public int RoomId { get; set; }
        public int RoomTypeId { get; set; }
        public int? DurationHoursOverride { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsActive { get; set; }
    }
}
