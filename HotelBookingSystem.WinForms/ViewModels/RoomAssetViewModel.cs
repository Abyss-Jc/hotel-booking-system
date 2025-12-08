using System.ComponentModel;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.WinForms.ViewModels;

public class RoomAssetViewModel
{
    [Category("System Info")]
    [DisplayName("Room Asset ID")]
    [Description("Unique identifier of the room-asset relation.")]
    [ReadOnly(true)]
    public int RoomAssetId { get; set; }

    [Category("Room Info")]
    [DisplayName("Room ID")]
    [Description("Identifier of the room.")]
    [ReadOnly(true)]
    public int RoomId { get; set; }

    [Category("Room Info")]
    [DisplayName("Room Number")]
    [Description("Number of the room this asset belongs to.")]
    [ReadOnly(true)]
    public string RoomNumber { get; set; } = string.Empty;

    [Category("Asset Info")]
    [DisplayName("Asset ID")]
    [Description("Identifier of the asset definition.")]
    [ReadOnly(true)]
    public int AssetId { get; set; }

    [Category("Asset Info")]
    [DisplayName("Asset Name")]
    [Description("Name of the asset.")]
    [ReadOnly(true)]
    public string AssetName { get; set; } = string.Empty;

    [Category("Status")]
    [DisplayName("Asset Status")]
    [Description("Current status of the asset in this room.")]
    public AssetStatus AssetStatus { get; set; }

    [Category("Maintenance")]
    [DisplayName("Last Maintenance Date")]
    [Description("The last time this asset was maintained.")]
    [ReadOnly(true)]
    public DateTimeOffset? LastMaintenanceDate { get; set; }

    public RoomAssetViewModel() { }

    public RoomAssetViewModel(RoomAssetDto dto)
    {
        RoomAssetId = dto.RoomAssetId;
        RoomId = dto.RoomId;
        RoomNumber = dto.RoomNumber;
        AssetId = dto.AssetId;
        AssetName = dto.AssetName;
        AssetStatus = dto.AssetStatus;
        LastMaintenanceDate = dto.LastMaintenanceDate;
    }

    public void UpdateDto(RoomAssetDto dto)
    {
        dto.AssetStatus = AssetStatus;
        dto.LastMaintenanceDate = LastMaintenanceDate;
    }
}