using AutoMapper;
using FluentValidation;
using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Application.Contracts.Validators;
using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.EntityFrameworkCore.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.AppService
{
    public class HotelAppService(HotelRepository hotelRepository,IMapper mapper,
        IValidator<CreateHotelDto> HotelCreateValidator, IValidator<ViewHotelDto> ViewHotelValidator,
        IValidator<UpdateHotelDto> HotelUpdateValidator, ICurrentUserService currentUserService,HotelDomainService hotelDomainService) : IHotelAppService
    {
        private readonly HotelRepository HotelRepository = hotelRepository;
        private readonly IMapper mapper = mapper;
        private readonly IValidator<CreateHotelDto> HotelCreateValidator = HotelCreateValidator;
        private readonly IValidator<ViewHotelDto> ViewHotelValidator = ViewHotelValidator;
        private readonly IValidator<UpdateHotelDto> HotelUpdateValidator = HotelUpdateValidator;
        private readonly ICurrentUserService CurrentUserService = currentUserService;
        private readonly HotelDomainService hotelDomainService = hotelDomainService;
        public async Task<ApiResults<CreateHotelDto>> CreateAsync(CreateHotelDto dto)
        {
            var validationResult = await HotelCreateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            Guid UserId = CurrentUserService.GetRequiredUserId();
            await HotelRepository.CheckHotelNotExistsAsync(dto.Name,dto.City);
            var Hotel = new Hotel
            {
                Name = dto.Name,
                Type = dto.Type,
                City = dto.City,
                AveragePoint = 0,
                OwnerId = UserId
            };
            await HotelRepository.AddHotelAsync(Hotel);
            return new ApiResults<CreateHotelDto>
            {
                Success = true,
                Message = "Hotel başarıyla eklendi.",
                Data = dto
            };
        }

        public async Task<ApiResults<UpdateHotelDto>> UpdateAsync(UpdateHotelDto dto,Guid Id)
        {
            var validationResult = await HotelUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var hotel = await HotelRepository.CheckHotelExistsAsync(Id);
            var UpdatedHotel= await HotelRepository.UpdateHotel(dto.City,dto.Name,dto.Type,hotel);
            var UpdateHotelDto = mapper.Map<UpdateHotelDto>(UpdatedHotel);
            return new ApiResults<UpdateHotelDto>
            {
                Success = true,
                Message = "Hotel güncellenmiştir.",
                Data = UpdateHotelDto
            };

        }

        public async Task<ApiResultList<HotelDto>> ViewAsync(ViewHotelDto dto)
        {
            var validationResult = await ViewHotelValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var hotels = await HotelRepository.ViewAsync(dto.City,dto.FromDate,dto.ToDate);
            var hotelDtos = mapper.Map<List<HotelDto>>(hotels);
            return new ApiResultList<HotelDto>
            {
                Success = true,
                Message = "Hoteller listelenmiştir.",
                Data = hotelDtos
            };
        }
        public async Task<ApiResult> DeleteAsync(Guid HotelId)
        {
            var UserId = CurrentUserService.GetRequiredUserId();
            var hotel = await HotelRepository.CheckHotelExistsAsync(HotelId);
            if (hotel.OwnerId != UserId)
            {

            }
            hotel.IsDeleted = true;
            await HotelRepository.UpdateAsync(hotel);
            return new ApiResult
            {
                Success = true,
                Message = "Hotel başarıyla silindi."
            };
        }
    }
}
