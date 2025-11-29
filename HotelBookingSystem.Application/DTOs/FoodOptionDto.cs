namespace HotelBookingSystem.Application.DTOs
{
    public class FoodOptionDto
    {
        public int FoodOptionId { get; set; }
        public string OptionName { get; set; } = string.Empty; // "Unlimited", "Limited5", "Limited10", "None"
        public int? MealLimit { get; set; } // null = ilimitado
        public decimal Price { get; set; }
    }
}