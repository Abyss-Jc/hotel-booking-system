namespace HotelBookingSystem.WinForms.ViewModels;

using System.ComponentModel;
using System.Runtime.CompilerServices;
using HotelBookingSystem.Application.DTOs;

// 1. Agregamos la interfaz explícita
public class CreateHotelViewModel : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private string _address = string.Empty;
    private string _contactPhone = string.Empty;
    private string _email = string.Empty;
    private int _defaultBookingHours = 24;
    private int _createdBy;

    public event PropertyChangedEventHandler? PropertyChanged;

    [Category("General")]
    [DisplayName("Name")]
    [Description("Hotel display name.")]
    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    [Category("General")]
    [DisplayName("Address")]
    [Description("Hotel address.")]
    public string Address
    {
        get => _address;
        set => SetField(ref _address, value);
    }

    [Category("Contact")]
    [DisplayName("Contact Phone")]
    [Description("Primary contact phone number.")]
    public string ContactPhone
    {
        get => _contactPhone;
        set => SetField(ref _contactPhone, value);
    }

    [Category("Contact")]
    [DisplayName("Email")]
    [Description("Contact email address.")]
    public string Email
    {
        get => _email;
        set => SetField(ref _email, value);
    }

    [Category("Defaults")]
    [DisplayName("Default Booking Hours")]
    [Description("Default duration for new bookings.")]
    public int DefaultBookingHours
    {
        get => _defaultBookingHours;
        set => SetField(ref _defaultBookingHours, value);
    }

    
    [Browsable(false)] 
    public int CreatedBy
    {
        get => _createdBy;
        set => SetField(ref _createdBy, value);
    }

    public CreateHotelViewModel() { }

    
    public CreateHotelViewModel(int currentAdminId) 
    {
        _createdBy = currentAdminId;
    }

    public CreateHotelDto ToDto()
    {
        return new CreateHotelDto
        {
            Name = Name ?? string.Empty,
            Address = Address ?? string.Empty,
            ContactPhone = ContactPhone ?? string.Empty,
            Email = Email ?? string.Empty,
            DefaultBookingHours = DefaultBookingHours,
            CreatedBy = CreatedBy
        };
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}   