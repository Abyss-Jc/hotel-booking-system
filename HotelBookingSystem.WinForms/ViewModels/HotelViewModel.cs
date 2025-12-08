using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels;

public class HotelViewModel
{
    [Category("System Info")]
    [DisplayName("Hotel ID")]
    [Description("Unique identifier of the hotel.")]
    [ReadOnly(true)]
    public int HotelId { get; set; }

    [Category("Details")]
    [DisplayName("Name")]
    [Description("The official name of the hotel.")]
    public string Name { get; set; } = string.Empty;

    [Category("Details")]
    [DisplayName("Address")]
    [Description("The physical address of the hotel.")]
    public string Address { get; set; } = string.Empty;

    [Category("Contact")]
    [DisplayName("Contact Phone")]
    [Description("Main contact phone number for the hotel.")]
    public string ContactPhone { get; set; } = string.Empty;

    [Category("Contact")]
    [DisplayName("Email")]
    [Description("Main contact email for the hotel.")]
    public string Email { get; set; } = string.Empty;

    [Category("Configuration")]
    [DisplayName("Default Booking Hours")]
    [Description("Default booking duration in hours for this hotel.")]
    public int DefaultBookingHours { get; set; }

    [Category("Status")]
    [DisplayName("Is Active")]
    [Description("Indicates whether the hotel is active in the system.")]
    public bool IsActive { get; set; }

    public HotelViewModel() { }

    public HotelViewModel(HotelDto dto)
    {
        HotelId = dto.HotelId;
        Name = dto.Name;
        Address = dto.Address;
        ContactPhone = dto.ContactPhone;
        Email = dto.Email;
        DefaultBookingHours = dto.DefaultBookingHours;
        IsActive = dto.IsActive;
    }

    
    public void UpdateDto(HotelDto dto)
    {
        dto.Name = Name;
        dto.Address = Address;
        dto.ContactPhone = ContactPhone;
        dto.Email = Email;
        dto.DefaultBookingHours = DefaultBookingHours;
        dto.IsActive = IsActive;
        
    }

    public UpdateHotelDto ToUpdateDto()
    {
        return new UpdateHotelDto
        {
            HotelId = HotelId,
            Name = Name,
            Address = Address,
            ContactPhone = ContactPhone,
            Email = Email,
            DefaultBookingHours = DefaultBookingHours,
            IsActive = IsActive
        };
    }
}