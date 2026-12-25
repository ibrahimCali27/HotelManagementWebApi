using FluentValidation;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.Validators
{
    public class CreateRoomValidator : AbstractValidator<CreateRoomDto>
    {
        public CreateRoomValidator() 
        {
            RuleFor(x => x.RoomType).IsInEnum();
            RuleFor(x => x.Price).NotEmpty();
            RuleFor(x => x.RoomNumber).NotEmpty();
            RuleFor(x => x.Capacity).NotEmpty();
        }
    }
    public class UpdateRoomValidator : AbstractValidator<UpdateRoomDto>
    {
        public UpdateRoomValidator()
        {
            RuleFor(x => x.RoomType).NotEmpty();
            RuleFor(x => x.Price).NotEmpty();
            RuleFor(x => x.RoomNumber).NotEmpty();
            RuleFor(x => x.Capacity).NotEmpty();
        }
    }
    public class CheckAvailabilityValidator : AbstractValidator<CheckAvaliabilityDto>
    {
        public CheckAvailabilityValidator()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            RuleFor(x => x.FromDate)
                .NotEmpty()
                .WithMessage("Giriş tarihi zorunludur.")
                .GreaterThanOrEqualTo(today)
                .WithMessage("Giriş tarihi bugünden önce olamaz.");

            RuleFor(x => x.ToDate)
                .NotEmpty()
                .WithMessage("Çıkış tarihi zorunludur.")
                .GreaterThan(x => x.FromDate)
                .When(x => x.FromDate != default)
                .WithMessage("En az 1 gece konaklama için çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }
    }

}
