namespace HotelBookingSystem.Application.DTOs
{
   
    public class CreateHotelDto
    {
        public string Name { get; set; } = string.Empty;
        
        public string Address { get; set; } = string.Empty;
        
        public string ContactPhone { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        
        public int DefaultBookingHours { get; set; }
        
        public int CreatedBy { get; set; }
    }
}

