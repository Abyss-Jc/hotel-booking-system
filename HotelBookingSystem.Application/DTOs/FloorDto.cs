namespace HotelBookingSystem.Application.DTOs
{
    public class FloorDto
    {
        public int FloorId { get; set; }
        public int HotelId { get; set; }
        public int FloorNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
    }
}