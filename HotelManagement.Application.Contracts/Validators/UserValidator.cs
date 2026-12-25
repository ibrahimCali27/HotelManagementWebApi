using FluentValidation;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.Validators
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(HotelConsts.PasswordMinLength)
                .WithMessage($"Şifre en az {HotelConsts.PasswordMinLength} karakterli olmalıdır.");
        }
    }
    public class UserCreateValidator : AbstractValidator<CreateUserDto>
    {
        public UserCreateValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("İsim boş bırakılamaz.")
                .MinimumLength(HotelConsts.NameMinLength)
                .WithMessage($"İsim en az {HotelConsts.NameMinLength} karakter olmalıdır.").
                MaximumLength(HotelConsts.NameMaxLength)
                .WithMessage($"İsim en fazla {HotelConsts.NameMinLength} karakter olmalıdır.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Surname)
                .NotEmpty()
                .WithMessage("Soyisim boş bırakılamaz.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(HotelConsts.PasswordMinLength)
                .WithMessage($"Şifre en az {HotelConsts.PasswordMinLength} karakterli olmalıdır.");

            RuleFor(X => X.Roles).NotEqual(Domain.Shared.Enums.UserType.Admin).WithMessage("Admin rolü seçilemez.")
                .IsInEnum()
                .WithMessage("Bir rol seçilmelidir.");

        }
    }
    public class UserUpdateValidator : AbstractValidator<UpdateUserDto>
    {
        public UserUpdateValidator()
        {
            RuleFor(x => x.FullName)
                .MinimumLength(HotelConsts.NameMinLength)
                .WithMessage($"İsim en az {HotelConsts.NameMinLength} karakter olmalıdır.").
                MaximumLength(HotelConsts.NameMaxLength)
                .WithMessage($"İsim en fazla {HotelConsts.NameMinLength} karakter olmalıdır.");

            RuleFor(x => x.Surname).NotEmpty()
                .WithMessage("Soyisim boş bırakılamaz.");

            RuleFor(x => x.Password)
                .MinimumLength(HotelConsts.PasswordMinLength)
                .WithMessage($"Şifre en az {HotelConsts.PasswordMinLength} karakterli olmalıdır.");

        }
    }
    public class BalanceUpdateValidator : AbstractValidator<UpdateBalanceDto>
    {
        public BalanceUpdateValidator()
        {
            RuleFor(x => x.Balance).GreaterThan(0).WithMessage("0 ile 0'dan küçük bakiye atılamaz.");
        }
    }
}
