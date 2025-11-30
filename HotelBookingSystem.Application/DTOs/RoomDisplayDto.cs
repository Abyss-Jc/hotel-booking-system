namespace HotelBookingSystem.Application.DTOs
{
    public class RoomDisplayDto
    {
        public string RoomNumber { get; set; } = string.Empty;
        public int Floor { get; set; }
        public string RoomTypeName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        
       
        
    }
}