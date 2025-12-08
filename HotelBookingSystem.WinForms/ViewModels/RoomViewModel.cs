using HotelBookingSystem.Application.DTOs;
using System.ComponentModel;
using HotelBookingSystem.WinForms.ViewModels;

namespace HotelBookingSystem.WinForms.ViewModels;

public class RoomViewModel
{
    [Category("System Info")]
    [DisplayName("Room ID")]
    [Description("Unique identifier of the room.")]
    [ReadOnly(true)]
    public int RoomId { get; set; }
    
    [Category("Details")]
    [DisplayName("Room Number")]
    [Description("The physical number of the room.")]
    [ReadOnly(true)]
    public string RoomNumber { get; set; } = string.Empty;
    
    [Category("Details")]
    [DisplayName("Floor Number")]
    [Description("The floor on which the room is located.")]
    [ReadOnly(true)]
    public int FloorNumber { get; set; }
    
    [Category("Details")]
    [DisplayName("Hotel Name")]
    [Description("The name of the hotel.")]
    [ReadOnly(true)]
    public string HotelName { get; set; } = string.Empty;
    
    [Category("Details")]
    [DisplayName("Duration Hours Override")]
    [Description("Overrides the default booking duration in hours for this room.")]
    public int? DurationHoursOverride { get; set; }
    
    [Browsable(false)]
    public int RoomTypeId { get; set; }

    [Category("Details")]
    [DisplayName("Room Type")]
    [Description("The type/category of the room.")]
    [TypeConverter(typeof(RoomTypeConverter))]
    public string RoomTypeName { get; set; } = string.Empty;
    
    [Category("Pricng")]
    [DisplayName("Base Price")]
    [Description("The base price of the room,, based on room type.")]
    [ReadOnly(true)]
    public decimal BasePrice { get; set; }
    
    [Category("Status")]
    [DisplayName("Is Available")]
    [Description("Indicates whether the room is available for booking.")]
    public bool IsAvailable { get; set; }
    
    [Category("Status")]
    [DisplayName("Is Active")]
    [Description("Indicates whether the room is active in the system.")]
    public bool IsActive { get; set; }
    [Category("Assets")]
    [DisplayName("Asset Summary")]
    [Description("A summary of assets associated with the room.")]
    [ReadOnly(true)]
    public string AssetSummary { get; set; } = string.Empty;

    public RoomViewModel() { }

    public RoomViewModel(RoomDto dto)
    {
        RoomId = dto.RoomId;
        RoomNumber = dto.RoomNumber;
        FloorNumber = dto.FloorNumber;
        HotelName = dto.HotelName;
        DurationHoursOverride = dto.DurationHoursOverride;
        RoomTypeId = dto.RoomTypeId;
        RoomTypeName = dto.RoomTypeName;
        BasePrice = dto.BasePrice;
        IsAvailable = dto.IsAvailable;
        IsActive = dto.IsActive;
        AssetSummary = dto.AssetSummary;
    }

    public UpdateRoomDto ToUpdateDto()
    {
        return new UpdateRoomDto
        {
            RoomId = RoomId,
            RoomTypeId = RoomTypeId,
            DurationHoursOverride = DurationHoursOverride,
            IsAvailable = IsAvailable,
            IsActive = IsActive
        };
    }
    
    public void UpdateDto(RoomDto dto)
    {
        dto.RoomTypeId = RoomTypeId;
        dto.RoomTypeName = RoomTypeName;
        dto.DurationHoursOverride = DurationHoursOverride;
        dto.IsAvailable = IsAvailable;
        dto.IsActive = IsActive;
    }

}