using AutoMapper;
using FluentValidation;
using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Application.Contracts.Validators;
using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.Repository;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.AppService
{
    public class CommentAppService(IHttpContextAccessor httpContextAccessor, UserDomainService userDomainService,
        ICurrentUserService currentUser,UserRepository userRepository,CommentRepository commentRepository, HotelRepository hotelRepository,
        IMapper mapper,CommentsValidator validations) : ICommentAppService
    {
        private readonly UserRepository userRepository = userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserDomainService _UserDomainService = userDomainService;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly CommentRepository commentRepository = commentRepository;
        private readonly HotelRepository hotelRepository = hotelRepository;
        private readonly IMapper mapper = mapper;
        private readonly CommentsValidator validationRules = validations;
        public async Task<ApiResults<CommentDto>> CreateAsync(CommentDto dto,Guid hotelId)
        {
            var validationResult = await validationRules.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            Guid UserId = _currentUser.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);
            _UserDomainService.UserNotFound(User);
            var comment = new Comments
            {
                Comment = dto.Comment,
                Point = dto.Point,
                UserId = UserId,
                HotelId = hotelId,
                IsDeleted = false
            };

            var commentCount = await commentRepository.GetCommentCount(hotelId);
            await commentRepository.AddCommentAsync(comment);
            await commentRepository.UpdateHotelPoint(dto.Point, hotelId, commentCount); 
            return new ApiResults<CommentDto>
            {
                Success = true,
                Message = "Yorum başarıyla oluşturuldu.",
                Data = dto
            };

        }

        public async Task<ApiResultList<CommentDto>> ViewGuestAsync()
        {
            Guid UserId = _currentUser.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);
            var comments = commentRepository.ViewUser(User);
            var commentDtoList = mapper.Map<List<CommentDto>>(comments);
            return new ApiResultList<CommentDto> { Success = true, Message = "Yorumlarınız aşağıdadır.", Data = commentDtoList };
        }
        public async Task<ApiResultList<CommentDto>> ViewOwnerAsync(Guid HotelId)
        {
            Guid UserId = _currentUser.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);
            var Hotel = await hotelRepository.CheckHotelExistsAsync(HotelId);

            _UserDomainService.UserNotOwner(UserId, Hotel.OwnerId);
            
            var comments = commentRepository.ViewOwner(User,HotelId);
            var commentDtoList = mapper.Map<List<CommentDto>>(comments);
            return new ApiResultList<CommentDto> { Success = true, Message = "Hotelinize ait yorumlar aşağıdadır.", Data = commentDtoList };
        }
    }
}
