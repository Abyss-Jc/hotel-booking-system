using FluentValidation;
using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Validators
{
    public class CreateFoodOrderDtoValidator:AbstractValidator<CreateFoodOrderDto>
    {
        public CreateFoodOrderDtoValidator()
        {
            RuleFor(x => x.BookingId).GreaterThan(0);
            RuleFor(x => x.ItemName).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Quantity).GreaterThan(0);
            RuleFor(x => x.UnitPrice).GreaterThan(0);
        }
    }
}