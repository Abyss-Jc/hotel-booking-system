namespace HotelBookingSystem.Application.DTOs
{
    public class CreateFoodOrderDto
    {
        public int BookingId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}