using FluentValidation;
using HotelManagement.Application.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.Validators
{
    public class CreateReservationValidator : AbstractValidator<CreateReservationDto>
    {
        public CreateReservationValidator() 
        {
            RuleFor(x => x.PersonCount).GreaterThan(0).WithMessage("Lütfen kişi sayısını giriniz.");
            var today = DateOnly.FromDateTime(DateTime.Today);

            RuleFor(x => x.CheckIn)
                .NotEmpty()
                .WithMessage("Giriş tarihi zorunludur.")
                .GreaterThanOrEqualTo(today)
                .WithMessage("Giriş tarihi bugünden önce olamaz.");

            RuleFor(x => x.CheckOut)
                .NotEmpty()
                .WithMessage("Çıkış tarihi zorunludur.")
                .GreaterThan(x => x.CheckIn)
                .When(x => x.CheckIn != default)
                .WithMessage("En az 1 gece konaklama için çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }
    }
    public class UpdateReservationValidator : AbstractValidator<UpdateReservationDto>
    {
        public UpdateReservationValidator()
        {
            RuleFor(x => x.PersonCount).NotEmpty().GreaterThan(0);
            var today = DateOnly.FromDateTime(DateTime.Today);

            RuleFor(x => x.CheckIn)
                .NotEmpty()
                .WithMessage("Giriş tarihi zorunludur.")
                .GreaterThanOrEqualTo(today)
                .WithMessage("Giriş tarihi bugünden önce olamaz.");

            RuleFor(x => x.CheckOut)
                .NotEmpty()
                .WithMessage("Çıkış tarihi zorunludur.")
                .GreaterThan(x => x.CheckIn)
                .When(x => x.CheckIn != default)
                .WithMessage("En az 1 gece konaklama için çıkış tarihi giriş tarihinden sonra olmalıdır.");
        }
    }
}
