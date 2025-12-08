using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels;

public class FloorViewModel
{
    [Category("System Info")]
    [DisplayName("Floor ID")]
    [Description("Unique identifier of the floor.")]
    [ReadOnly(true)]
    public int FloorId { get; set; }

    [Category("Hotel Info")]
    [DisplayName("Hotel ID")]
    [Description("Identifier of the hotel that owns this floor.")]
    [ReadOnly(true)]
    public int HotelId { get; set; }

    [Category("Details")]
    [DisplayName("Floor Number")]
    [Description("The floor number within the hotel.")]
    [ReadOnly(true)]
    public int FloorNumber { get; set; }

    [Category("Details")]
    [DisplayName("Description")]
    [Description("Description of this floor.")]
    public string Description { get; set; } = string.Empty;

    [Category("Hotel Info")]
    [DisplayName("Hotel Name")]
    [Description("Name of the parent hotel.")]
    [ReadOnly(true)]
    public string HotelName { get; set; } = string.Empty;

    public FloorViewModel() { }

    public FloorViewModel(FloorDto dto)
    {
        FloorId = dto.FloorId;
        HotelId = dto.HotelId;
        FloorNumber = dto.FloorNumber;
        Description = dto.Description;
        HotelName = dto.HotelName;
    }

    public void UpdateDto(FloorDto dto)
    {
        dto.Description = Description;
    }

    public UpdateFloorDto ToUpdateDto()
    {
        return new UpdateFloorDto
        {
            FloorId = FloorId,
            Description = Description
        };
    }
}