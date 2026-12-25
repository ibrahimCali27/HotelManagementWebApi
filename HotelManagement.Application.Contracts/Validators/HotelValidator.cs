using FluentValidation;
using HotelManagement.Application.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.Validators
{
    public class HotelCreateValidator : AbstractValidator<CreateHotelDto>
    {
        public HotelCreateValidator()
        {
            RuleFor(dto => dto.City)
                .NotEmpty().
                WithMessage("Şehir girilmelidir.");
            RuleFor(dto => dto.Name)
                .NotEmpty()
                .WithMessage("Hotel ismi girilmelidir.");
            RuleFor(dto => dto.Type)
                .NotEmpty().
                WithMessage("Hotel türü girilmelidir.");
        }
    }
    public class HotelUpdateValidator : AbstractValidator<UpdateHotelDto>
    {
        public HotelUpdateValidator()
        {
            RuleFor(dto => dto.City)
                .NotEmpty().
                WithMessage("Şehir girilmelidir.");
            RuleFor(dto => dto.Name)
                .NotEmpty()
                .WithMessage("Hotel ismi girilmelidir.");
            RuleFor(dto => dto.Type)
                .NotEmpty().
                WithMessage("Hotel türü girilmelidir.");
        }
    }
    public class ViewHotelValidator : AbstractValidator<ViewHotelDto>
    {
        public ViewHotelValidator()
        {
            RuleFor(dto => dto.City).NotEmpty().
                WithMessage("Şehir girilmelidir.");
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