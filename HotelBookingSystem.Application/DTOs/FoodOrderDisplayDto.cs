namespace HotelBookingSystem.Application.DTOs
{
    public class FoodOrderDisplayDto
    {
        public string ItemName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}