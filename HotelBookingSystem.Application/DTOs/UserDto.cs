using System.Collections.Generic;

namespace HotelBookingSystem.Application.DTOs
{
    public class UserDto
    {

        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new List<string>();
        
        public string RolesSummary => string.Join(", ", Roles);

    }
    
}