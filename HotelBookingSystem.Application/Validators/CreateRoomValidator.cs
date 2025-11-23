using HotelBookingSystem.Application.DTOs;

namespace HotelBookingSystem.Application.Validators
{
    using FluentValidation;

    public class CreateRoomDtoValidator : AbstractValidator<CreateRoomDto>
    {
        public CreateRoomDtoValidator()
        {
            RuleFor(x => x.FloorId).GreaterThan(0);
            RuleFor(x => x.RoomTypeId).GreaterThan(0);
            RuleFor(x => x.RoomNumber).NotEmpty().Length(1, 10);
        }
    }}