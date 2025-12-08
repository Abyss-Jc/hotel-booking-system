using System;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Validators
{
    public static class FloorUpdateValidator
    {
        public static void Validate(UpdateFloorDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.FloorId <= 0)
                throw new ArgumentException("Invalid floor ID.");

            ValidateDescription(dto.Description);
        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Floor description is required.");

            if (description.Length > 500)
                throw new ArgumentException("Floor description cannot exceed 500 characters.");
        }
    }
}


