
using System.Collections.Generic;

namespace HotelBookingSystem.Application.DTOs
{
    public class HotelDto
    {
        public int HotelId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string ContactPhone { get; set; }  = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int DefaultBookingHours { get; set; }
        public bool IsActive { get; set; }
        
        public List<FloorDto> Floors { get; set; }= new List<FloorDto>();
    }
}
