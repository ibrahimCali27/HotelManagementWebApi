using HotelManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using HotelManagement.Application.Contracts.DTOs;


namespace HotelManagement.Application.Contracts.Interfaces
{
    public interface IJWTAppService
    {
        public string GenerateToken(User user);
    }
   
        public interface ICurrentUserService
        {
            string? UserId { get; }
            bool IsAuthenticated { get; }
            ClaimsPrincipal? Principal { get; }
            bool IsInRole(string role);
            Guid GetRequiredUserId();


        }
    public interface IUserAppService
    {
        public Task<ApiResults<AuthResponseDto>> CreateAsync(CreateUserDto dto);
        public Task<ApiResults<AuthResponseDto>> LoginAsync(LoginDto dto);
        public Task<ApiResults<UserDto>> UpdateAsync(UpdateUserDto dto);
        public Task<ApiResults<UserDto>> UpdateBalanceAsync(UpdateBalanceDto dto);
        public  Task<ApiResult> DeleteUserAsync(Guid id);

    }
    public interface IHotelAppService
    {
        public Task<ApiResults<CreateHotelDto>> CreateAsync(CreateHotelDto dto);
        public Task<ApiResults<UpdateHotelDto>> UpdateAsync(UpdateHotelDto dto,Guid Id);
        public Task<ApiResultList<HotelDto>> ViewAsync(ViewHotelDto dto);
        public Task<ApiResult> DeleteAsync(Guid HotelId);
    }
    public interface IRoomAppService
    {
        public Task<ApiResults<RoomDto>> CreateAsync(CreateRoomDto dto, Guid HotelId);
        public Task<ApiResults<RoomDto>> UpdateAsync(UpdateRoomDto dto, Guid HotelId,Guid RoomId);
        public Task<ApiResult> DeleteAsync(Guid RoomId, Guid HotelId);
        public Task<ApiResultList<RoomDto>> ViewAsync(CheckAvaliabilityDto dto,Guid HotelId);
    }
    public interface IReservationAppService
    {
        public Task<ApiResults<CreateReservationDto>> CreateAsync(CreateReservationDto dto, Guid RoomId, Guid HotelId);
        public Task<ApiResults<UpdateReservationDto>> UpdateAsync(Guid reservationId, UpdateReservationDto dto);
        public Task<ApiResult>DeleteAsync(Guid reservationId);
        public Task<ApiResultList<ReservationDto>> ViewGuestAsync(ReservationFilterDto dto);
        public Task<ApiResultList<ReservationDto>> ViewOwnerAsync(ReservationFilterDto dto);
    }
    public interface ITransactionAppService
    {
        public Task<ApiResults<TransactionDto>> CreateAsync(ReservationDto reservationDto);
        public Task<ApiResultList<TransactionDto>> ViewAsync(ReservationDto reservationDto);
    }
    public interface ICommentAppService
    {
        public Task<ApiResults<CommentDto>> CreateAsync(CommentDto dto,Guid HotelId);
        public Task<ApiResultList<CommentDto>> ViewGuestAsync();
        public Task<ApiResultList<CommentDto>> ViewOwnerAsync(Guid HotelId);

    }
    public interface IBackgroundAppService
    {
        public Task<ApiResult> ReservationBackgroundUpdate();
    }
}
