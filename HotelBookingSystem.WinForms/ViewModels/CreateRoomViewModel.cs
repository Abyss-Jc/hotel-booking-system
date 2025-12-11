using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.WinForms.ViewModels;

public class CreateRoomViewModel : INotifyPropertyChanged
{
    private int _floorId;
    private int _roomTypeId;
    private string _roomTypeName = string.Empty;
    private string _roomNumber = string.Empty;
    private int? _durationHoursOverride;
    private int _createdByUserId;

    public event PropertyChangedEventHandler? PropertyChanged;

    [Browsable(false)]
    public int FloorId
    {
        get => _floorId;
        set => SetField(ref _floorId, value);
    }

    [Browsable(false)]
    public int RoomTypeId
    {
        get => _roomTypeId;
        set => SetField(ref _roomTypeId, value);
    }

    [Category("Details")]
    [DisplayName("Room Type")]
    [Description("Select the room type")]
    [TypeConverter(typeof(RoomTypeConverter))]
    public string RoomTypeName
    {
        get => _roomTypeName;
        set => SetField(ref _roomTypeName, value);
    }

    

    [Category("Defaults")]
    [DisplayName("Duration Hours Override")]
    [Description("Optional override in hours for bookings in this room.")]
    public int? DurationHoursOverride
    {
        get => _durationHoursOverride;
        set => SetField(ref _durationHoursOverride, value);
    }

    [Browsable(false)]
    public int CreatedByUserId
    {
        get => _createdByUserId;
        set => SetField(ref _createdByUserId, value);
    }

    public CreateRoomViewModel() { }

    public CreateRoomViewModel(int floorId, int createdByUserId = 0)
    {
        _floorId = floorId;
        _createdByUserId = createdByUserId;
    }

    public CreateRoomDto ToDto()
    {
        var dto = new CreateRoomDto
        {
            FloorId = FloorId,
            RoomTypeId = RoomTypeId,
            DurationHoursOverride = DurationHoursOverride,
            CreatedByUserId = CreatedByUserId
        };

        // Si no tenemos RoomTypeId, intentamos resolverlo por nombre
        if (dto.RoomTypeId == 0 && !string.IsNullOrWhiteSpace(RoomTypeName))
        {
            var rt = RoomTypeConverter.RoomTypes.FirstOrDefault(x => x.TypeName == RoomTypeName);
            if (rt != null)
                dto.RoomTypeId = rt.RoomTypeId;
        }

        return dto;
    }

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}