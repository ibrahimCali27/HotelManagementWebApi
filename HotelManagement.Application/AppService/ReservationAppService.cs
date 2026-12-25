using AutoMapper;
using FluentValidation;
using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.Domain.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.AppService
{
    public class ReservationAppService(IRoomRepository roomRepository, IReservationRepository reservationRepository,
        IUserRepository userRepository, ICurrentUserService currentUserService, ITransactionRepository transactionRepository,
        IMapper mapper,IValidator<CreateReservationDto> validator,IValidator<UpdateReservationDto> validator1,ReservationDomainService reservationDomain) : IReservationAppService
    {
        private readonly IReservationRepository reservationRepository = reservationRepository;
        private readonly IMapper mapper = mapper;
        private readonly IRoomRepository roomRepository = roomRepository;
        private readonly IUserRepository userRepository = userRepository;
        private readonly ICurrentUserService currentUserService = currentUserService;
        private readonly ITransactionRepository transactionRepository = transactionRepository;
        private readonly IValidator<CreateReservationDto> CreateValidator = validator;
        private readonly IValidator<UpdateReservationDto> UpdateValidator = validator1;
        private readonly ReservationDomainService reservationDomainService = reservationDomain;
        public async Task<ApiResults<CreateReservationDto>> CreateAsync(CreateReservationDto dto, Guid RoomId, Guid HotelId)
        {
            //Validation
            var validationResult = CreateValidator.Validate(dto);
            if (!validationResult.IsValid) { throw new ValidationException(validationResult.Errors);}

            var UserId = currentUserService.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);
            var Room = await roomRepository.CheckExistenceUpdate(RoomId, HotelId);
            await reservationRepository.CheckConflictCreate(RoomId, dto.CheckIn,dto.CheckOut);
            await reservationRepository.CheckPersonCount(Room, dto.PersonCount);
            //await reservationRepository.CheckBalance(dto.Payment, Room.Price, RoomNumber, HotelId);

            var Reservation = new Reservation
            {
                UserId = UserId,
                PersonCount = dto.PersonCount,
                CheckIn = dto.CheckIn,
                CheckOut = dto.CheckOut,
                RoomId = Room.Id,
                HotelId = HotelId,
                Status = ReservationType.Confirmed
            };
            await reservationRepository.AddReservation(Reservation);

            await transactionRepository.AddTransaction(User, Reservation, TransactionType.Payment);

            var ReservationDto = mapper.Map<CreateReservationDto>(Reservation);
            Log.ForContext("Service", nameof(ReservationAppService))
   .ForContext("Method", nameof(CreateAsync))
   .Information(
       "Rezervasyon oluşturuldu. Reservation: {Reservation}",
       ReservationDto);
            return new ApiResults<CreateReservationDto>
            {
                Success = true,
                Message = "Rezervasyonunuz başarıyla oluşturuldu.",
                Data = ReservationDto
            };
        }

        public async Task<ApiResults<UpdateReservationDto>> UpdateAsync(Guid reservationId, UpdateReservationDto dto)
        {
            var validationResult = UpdateValidator.Validate(dto);
            if (!validationResult.IsValid) { throw new ValidationException(validationResult.Errors); }
            var UserId = currentUserService.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);
            reservationDomainService.ReservationDatesFaulty(dto.CheckIn, dto.CheckOut);

            var reservation = await reservationRepository.GetReservationById(reservationId);

            reservationDomainService.ReservationNotExist(reservation);

            // Kendi kaydı (r.Id != reservation.Id) hariç çakışma var mı kontrol et
            await reservationRepository.CheckConflict(reservation, dto.CheckIn, dto.CheckOut);
            await reservationRepository.CheckUpdatedBalance(reservation, dto.CheckIn, dto.CheckOut);

            reservation.CheckIn = dto.CheckIn;
            reservation.CheckOut = dto.CheckOut;
            reservation.PersonCount = dto.PersonCount;

            await reservationRepository.UpdateReservation(reservation);

            await transactionRepository.AddTransaction(User, reservation, TransactionType.Refund);
            var resultDto = mapper.Map<UpdateReservationDto>(reservation);
            return new ApiResults<UpdateReservationDto>
            {
                Success = true,
                Message = "Rezervasyon başarıyla güncellendi.",
                Data = resultDto
            };
        }

        public async Task<ApiResultList<ReservationDto>> ViewGuestAsync(
    ReservationFilterDto filter)
        {
            var userId = currentUserService.GetRequiredUserId();

            var user = await userRepository.GetByIdAsync(userId);

            var reservations = await reservationRepository.GetReservationGuest(
                user,
                filter.Status,
                filter.CheckIn,
                filter.CheckOut,
                filter.HotelId,
                filter.PageNumber,
                filter.PageSize);

            return new ApiResultList<ReservationDto>
            {
                Success = true,
                Message = "Rezervasyonlarınız:",
                Data = mapper.Map<List<ReservationDto>>(reservations)
            };
        }
        public async Task<ApiResultList<ReservationDto>> ViewOwnerAsync(ReservationFilterDto dto)
        {
            var UserId = currentUserService.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);
            var reservations = await reservationRepository.GetReservationOwner(User, dto.Status, dto.CheckIn, dto.CheckOut, dto.HotelId, dto.PageNumber, dto.PageSize);
            var ReservationsDto = mapper.Map<List<ReservationDto>>(reservations);
            return new ApiResultList<ReservationDto>
            {
                Success = true,
                Message = "Otellerinize ait rezervasyonlar:",
                Data = ReservationsDto
            };
        }
        public async Task<ApiResult> DeleteAsync(Guid reservationId)
        {
            var UserId = currentUserService.GetRequiredUserId();
            var User = await userRepository.GetByIdAsync(UserId);

            var reservation = await reservationRepository.GetReservationById(reservationId);

            reservationDomainService.ReservationNotExist(reservation);
            if (reservation.CheckIn.DayNumber - DateOnly.FromDateTime(DateTime.Now).DayNumber < 2)
            {
                var reservationdto = mapper.Map<ReservationDto>(reservation);
                await transactionRepository.AddTransaction(User, reservation, TransactionType.Fine);
            }
                reservation.Status = ReservationType.Cancelled;
            reservation.IsDeleted = true;
            await transactionRepository.AddTransaction(User, reservation, TransactionType.Refund);
            var reservationDto = mapper.Map<ReservationDto>(reservation);
            Log.ForContext("Service", nameof(ReservationAppService))
.ForContext("Method", nameof(DeleteAsync))
.Warning(
   "Rezervasyon iptal edildi. Reservation: {Reservation}",
   reservationDto);
            return new ApiResult
            {
                Success = true,
                Message = "Rezervasyonunuz iptal edilmiştir.",
            };
        }
    }
}
