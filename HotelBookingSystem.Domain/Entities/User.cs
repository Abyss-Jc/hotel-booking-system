using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public int? CreatedBy { get; set; } // NULL for system seed
        public DateTimeOffset UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}