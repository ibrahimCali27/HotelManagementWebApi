using AutoMapper;
using FluentValidation;
using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Application.Contracts.Validators;
using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.AppService
{
    public class RoomAppService(IRoomRepository roomRepository,IMapper mapper,IValidator<CreateRoomDto> CreateRoomValidator,
        IValidator<UpdateRoomDto> UpdateRoomValidator,IValidator<CheckAvaliabilityDto> validator,RoomDomainService roomDomainService) : IRoomAppService
    {
        private readonly IRoomRepository _roomRepository = roomRepository;
        private readonly IMapper mapper = mapper;  
        private readonly IValidator<CreateRoomDto> CreateRoomValidator = CreateRoomValidator;
        private readonly IValidator<UpdateRoomDto> UpdateRoomValidator = UpdateRoomValidator;
        private readonly IValidator<CheckAvaliabilityDto> validator1 = validator;
        private readonly RoomDomainService roomDomain = roomDomainService;
        public async Task<ApiResults<RoomDto>> CreateAsync(CreateRoomDto dto,Guid HotelId)
        {
            var validationResult = await CreateRoomValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            await _roomRepository.CheckExistenceCreate(dto.RoomNumber, HotelId);
            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                RoomType = dto.RoomType,
                HotelId = HotelId,
                Capacity = dto.Capacity,
                Price = dto.Price
            };
            await _roomRepository.AddRoomAsync(room);
            var RoomDto = mapper.Map<RoomDto>(room);
            return new ApiResults<RoomDto>
            {
                Success = true,
                Message = "Oda eklenmiştir.",
                Data = RoomDto
            };
        }

        public async Task<ApiResult> DeleteAsync(Guid RoomId,Guid HotelId)
        {
            var room = await _roomRepository.CheckExistenceUpdate(RoomId, HotelId);
            await _roomRepository.DeleteRoomAsync(room);
            return new ApiResult { Success = true,Message = "Oda başarıyla silindi." };
            
        }

        public async Task<ApiResults<RoomDto>> UpdateAsync(UpdateRoomDto dto, Guid HotelId, Guid RoomId)
        {
            var validationResult = await UpdateRoomValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var room = await _roomRepository.CheckExistenceUpdate(RoomId, HotelId);
            var NotChanged = dto.Capacity == room.Capacity && dto.Price == room.Price && 
                dto.RoomNumber == room.RoomNumber && dto.RoomType == room.RoomType;
            roomDomain.RoomNotChanged(NotChanged);
            room.Capacity = dto.Capacity;
            room.Price = dto.Price;
            room.RoomNumber = dto.RoomNumber;
            room.RoomType = dto.RoomType;
            var RoomDto = mapper.Map<RoomDto>(room);
            await _roomRepository.UpdateRoomAsync(room);
            return new ApiResults<RoomDto>
            {
                Success = true,
                Message = "Oda başarıyla güncellendi.",
                Data = RoomDto
            };
        }

        public async Task<ApiResultList<RoomDto>> ViewAsync(
    CheckAvaliabilityDto dto,
    Guid HotelId)
        {
            var rooms = await _roomRepository.ViewAsync(
                dto.FromDate,
                dto.ToDate,
                HotelId,dto.PageNumber,dto.PageSize
            );

            var roomDtos = mapper.Map<List<RoomDto>>(rooms);

            return new ApiResultList<RoomDto>
            {
                Success = true,
                Message = "Müsait odalar:",
                Data = roomDtos
            };
        }
    }
}
