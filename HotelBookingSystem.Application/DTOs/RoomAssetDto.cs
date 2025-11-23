using System;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.DTOs
{
    public class RoomAssetDto
    {
        public int RoomAssetId { get; set; }
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty;
        public AssetStatus AssetStatus { get; set; }
        public DateTimeOffset? LastMaintenanceDate { get; set; }
    }
}