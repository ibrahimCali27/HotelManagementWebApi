using FluentValidation;
using HotelManagement.Application.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.Validators
{
    public class TransactionValidator : AbstractValidator<TransactionDto>
    {
        public TransactionValidator() 
        {
            RuleFor(x => x.Price).GreaterThan(0).NotEmpty().WithMessage("Ücret,0'dan büyük olmalıdır.");
            RuleFor(x => x.Type).NotEmpty();
        }
    }
}
