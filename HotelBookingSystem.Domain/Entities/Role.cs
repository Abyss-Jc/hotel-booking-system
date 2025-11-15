using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty; // "Customer", "Admin"
        
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}