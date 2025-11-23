namespace HotelBookingSystem.Domain.Exceptions
{
    public class InvalidBookingException : DomainException
    {
        public InvalidBookingException(string message) : base(message) { }
    }
}