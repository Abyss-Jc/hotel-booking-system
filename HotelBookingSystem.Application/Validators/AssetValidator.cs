using System;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Validators
{
    public static class AssetValidator
    {
        public static void Validate(Asset asset)
        {
            if (asset == null)
                throw new ArgumentNullException(nameof(asset));

            ValidateAssetName(asset.AssetName);
            ValidateDescription(asset.Description);
            
        }

        private static void ValidateAssetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Asset name is required");

            if (name.Length > 50)
                throw new ArgumentException("Asset name cannot exceed 50 characters");
        }

        private static void ValidateDescription(string description)
        {
            if (description != null && description.Length > 200)
                throw new ArgumentException("Asset description cannot exceed 200 characters");
        }
        
    }
}