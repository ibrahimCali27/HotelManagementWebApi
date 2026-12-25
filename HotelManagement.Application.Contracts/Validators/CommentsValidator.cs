using FluentValidation;
using HotelManagement.Application.Contracts.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.Validators
{
    public class CommentsValidator : AbstractValidator<CommentDto>
    {
        public CommentsValidator() 
        {
            RuleFor(x => x.Comment).NotEmpty();
            RuleFor(x=>x.Point).NotEmpty().GreaterThanOrEqualTo(0).LessThanOrEqualTo(100).WithMessage("Verilecek puan 0 ile 100 arasında olmalıdır.");
        
        }
    }
}
