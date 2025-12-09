namespace HotelBookingSystem.Application.DTOs
{
    using HotelBookingSystem.Domain.Enums;

    public class UpdateBookingDto
    {
        
        public int BookingId { get; set; }

        
        public int? RoomId { get; set; }
        public int? DurationHours { get; set; }
        public BookingStatus? Status { get; set; }
        public int? FoodOptionId { get; set; }
    }
}