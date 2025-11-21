using System;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Validators
{
    public static class BookingValidator
    {
        public static void Validate(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException(nameof(booking));

            ValidateDate(booking.CheckInDate);
            ValidateDuration(booking.DurationHours);
            ValidateBookingCode(booking.BookingCode);
            ValidateStatus(booking.BookingStatus);
        }

        private static void ValidateDate(DateTimeOffset checkIn)
        {
            var now = DateTimeOffset.UtcNow.AddHours(-1); // 1 hora de tolerancia

            if (checkIn < now)
                throw new ArgumentException("Check-in date cannot be in the past");

            var maxDate = now.AddDays(365); // Máximo 1 año en el futuro
            if (checkIn > maxDate)
                throw new ArgumentException("Check-in date cannot be more than 1 year in the future");
        }

        private static void ValidateDuration(int durationHours)
        {
            if (durationHours <= 0)
                throw new ArgumentException("Duration must be positive");

            if (durationHours > 168) // Máximo 1 semana
                throw new ArgumentException("Duration cannot exceed 168 hours (1 week)");
        }

        private static void ValidateBookingCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Booking code is required");

            if (code.Length != 8)
                throw new ArgumentException("Booking code must be exactly 8 characters");
        }

        private static void ValidateStatus(BookingStatus status)
        {
            if (!Enum.IsDefined(typeof(BookingStatus), status))
                throw new ArgumentException($"Invalid booking status: {status}");
        }
    }
}