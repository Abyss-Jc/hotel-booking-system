// HotelBookingSystem.Domain/Exceptions/DomainException.cs

using System;

namespace HotelBookingSystem.Domain.Exceptions
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }

   

}