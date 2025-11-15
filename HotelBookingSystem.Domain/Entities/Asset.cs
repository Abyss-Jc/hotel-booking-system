using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Domain.Entities
{
    public class Asset
    {
        public int AssetId { get; set; }
        public string AssetName { get; set; } = string.Empty; // "Bed", "TV", "AC", "Shower"
        public string Description { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }

        public ICollection<RoomAsset> RoomAssets { get; set; } = new List<RoomAsset>();
    }
}