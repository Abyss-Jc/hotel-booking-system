using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.WinForms.ViewModels;

public class BookingViewModel
{
    [Category("System Info")]
    [DisplayName("Booking ID")]
    [Description("Unique identifier of the booking.")]
    [ReadOnly(true)]
    public int BookingId { get; set; }

    [Category("Details")]
    [DisplayName("Booking Code")]
    [Description("Human-friendly booking code.")]
    [ReadOnly(true)]
    public string BookingCode { get; set; } = string.Empty;

    [Category("User")]
    [DisplayName("User ID")]
    [Description("Identifier of the user who made the booking.")]
    [ReadOnly(true)]
    public int UserId { get; set; }

    [Category("Room")]
    [DisplayName("Room ID")]
    [Description("Identifier of the booked room.")]
    [ReadOnly(true)]
    public int RoomId { get; set; }

    [Category("Room")]
    [DisplayName("Room Number")]
    [Description("Unique identifier of the booked room.")]
    [ReadOnly(true)]
    
    public string? RoomNumber { get; set; }

    [Category("Hotel")]
    [DisplayName("Hotel ID")]
    [Description("Identifier of the hotel.")]
    [ReadOnly(true)]
    public int HotelId { get; set; }

    [Category("Hotel")]
    [DisplayName("Hotel Name")]
    [Description("Name of the hotel.")]
    [ReadOnly(true)]
    public string? HotelName { get; set; }

    [Browsable(false)]
    public int? FoodOptionId { get; set; }

    [Category("Food")]
    [DisplayName("Food Option")]
    [Description("Name of the selected food option (if any).")]
    [TypeConverter(typeof(FoodOptionConverter))]
    public string? FoodOptionName { get; set; }

    [Category("Timing")]
    [DisplayName("Check-In Date")]
    [Description("Check-in date and time.")]
    
    public DateTimeOffset CheckInDate { get; set; }

    [Category("Timing")]
    [DisplayName("Check-Out Date")]
    [Description("Check-out date and time.")]
    [ReadOnly(true)]
    public DateTimeOffset CheckOutDate { get; set; }

    [Category("Timing")]
    [DisplayName("Duration (Hours)")]
    [Description("Total duration of the booking in hours.")]
    
    public int DurationHours { get; set; }

    [Category("Status")]
    [DisplayName("Booking Status")]
    [Description("Current status of the booking.")]
    public BookingStatus BookingStatus { get; set; }

    public BookingViewModel() { }

    public BookingViewModel(BookingDto dto)
    {
        BookingId = dto.BookingId;
        BookingCode = dto.BookingCode;
        UserId = dto.UserId;
        RoomId = dto.RoomId;
        RoomNumber = dto.RoomNumber;
        HotelId = dto.HotelId;
        HotelName = dto.HotelName;
        FoodOptionId = dto.FoodOptionId;
        FoodOptionName = dto.FoodOptionName;
        CheckInDate = dto.CheckInDate;
        CheckOutDate = dto.CheckOutDate;
        DurationHours = dto.DurationHours;
        BookingStatus = dto.BookingStatus;
    }

    public UpdateBookingDto ToUpdateDto()
    {
        return new UpdateBookingDto
        {
            BookingId = BookingId,
            DurationHours = DurationHours,
            Status = BookingStatus,
            FoodOptionId = FoodOptionId
        };
    }

    public void UpdateDto(BookingDto dto)
    {
        dto.BookingStatus = BookingStatus;
        dto.FoodOptionId = FoodOptionId;
        dto.FoodOptionName = FoodOptionName;
        dto.DurationHours = DurationHours;
        dto.CheckOutDate = dto.CheckOutDate.AddHours(DurationHours);
    }
}