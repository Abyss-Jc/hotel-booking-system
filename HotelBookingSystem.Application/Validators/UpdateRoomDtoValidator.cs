using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Validators
{
    using FluentValidation;

    public class UpdateRoomDtoValidator : AbstractValidator<UpdateRoomDto>
    {
        public UpdateRoomDtoValidator()
        {
            RuleFor(x => x.DurationHoursOverride)
                .GreaterThan(0)
                .When(x => x.DurationHoursOverride.HasValue);
            
        }
    }}