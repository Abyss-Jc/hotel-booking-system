using System;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Domain.Entities
{
    public class RoomAsset
    {
        public int RoomAssetId { get; set; }
        public int RoomId { get; set; }
        public int AssetId { get; set; }
        public AssetStatus AssetStatus { get; set; } // Enum mapeado a int
        public DateTimeOffset? LastMaintenanceDate { get; set; }

        public Room Room { get; set; } = null!;
        public Asset Asset { get; set; } = null!;
    }
}