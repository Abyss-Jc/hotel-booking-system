using System;
using HotelBookingSystem.Domain.Entities;

namespace HotelBookingSystem.Application.Validators
{
    public static class HotelValidator
    {
        public static void Validate(Hotel hotel)
        {
            if (hotel == null)
                throw new ArgumentNullException(nameof(hotel));

            ValidateName(hotel.Name);
            ValidateAddress(hotel.Address);
            ValidateDefaultBookingHours(hotel.DefaultBookingHours);
            ValidateContactInfo(hotel.ContactPhone, hotel.Email);
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Hotel name is required");

            if (name.Length > 100)
                throw new ArgumentException("Hotel name cannot exceed 100 characters");
        }

        private static void ValidateAddress(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Hotel address is required");

            if (address.Length > 500)
                throw new ArgumentException("Hotel address cannot exceed 500 characters");
        }

        private static void ValidateDefaultBookingHours(int hours)
        {
            if (hours <= 0 || hours > 168) // Máximo 1 semana
                throw new ArgumentException("Default booking hours must be between 1 and 168");
        }

        private static void ValidateContactInfo(string phone, string email)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Contact phone is required");

            if (phone.Length > 20)
                throw new ArgumentException("Contact phone cannot exceed 20 characters");

            if (!string.IsNullOrEmpty(email) && email.Length > 100)
                throw new ArgumentException("Email cannot exceed 100 characters");
        }
    }
}