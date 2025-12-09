using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels;

public class FoodOrderViewModel
{
    [Category("System Info")]
    [DisplayName("Food Order ID")]
    [Description("Unique identifier of the food order.")]
    [ReadOnly(true)]
    public int FoodOrderId { get; set; }

    [Category("Booking")]
    [DisplayName("Booking ID")]
    [Description("Identifier of the related booking.")]
    [ReadOnly(true)]
    public int BookingId { get; set; }

    [Category("Details")]
    [DisplayName("Item Name")]
    [Description("Name of the ordered item.")]
    [ReadOnly(true)]
    public string ItemName { get; set; } = string.Empty;

    [Category("Details")]
    [DisplayName("Quantity")]
    [Description("Number of items ordered.")]
    [ReadOnly(true)]
    public int Quantity { get; set; }

    [Category("Pricing")]
    [DisplayName("Unit Price")]
    [Description("Price per unit of the ordered item.")]
    [ReadOnly(true)]
    public decimal UnitPrice { get; set; }

    [Category("Timing")]
    [DisplayName("Order Time")]
    [Description("Timestamp when the order was placed.")]
    [ReadOnly(true)]
    public DateTimeOffset OrderTime { get; set; }

    [Category("Details")]
    [DisplayName("Meal Number")]
    [Description("Optional meal number within the booking.")]
    [ReadOnly(true)]
    public int? MealNumber { get; set; }

    public FoodOrderViewModel() { }

    public FoodOrderViewModel(FoodOrderDto dto)
    {
        FoodOrderId = dto.FoodOrderId;
        BookingId = dto.BookingId;
        ItemName = dto.ItemName;
        Quantity = dto.Quantity;
        UnitPrice = dto.UnitPrice;
        OrderTime = dto.OrderTime;
        MealNumber = dto.MealNumber;
    }
}

