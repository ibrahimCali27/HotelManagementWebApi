using HotelManagement.Application.AppService;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.HttpApi.Host.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api")]
    public class ReservationController : ControllerBase
    {
        private readonly ReservationAppService ReservationAppService;
        
        public ReservationController(ReservationAppService reservationAppService, ICurrentUserService userAppService) 
        {
            ReservationAppService = reservationAppService;
        }

        [Authorize(Roles = "Guest")]
        [HttpPost("reservations/{HotelId}/{RoomId}/create")]
        public async Task<IActionResult> CreateAsync(CreateReservationDto dto,Guid HotelId,Guid RoomId)
        {
            var result = await ReservationAppService.CreateAsync(dto,RoomId,HotelId);
            return Ok(result);
        }
        
        [Authorize(Roles = "Guest")]
        [HttpPut("reservations/{ReservationId}/update")]
        public async Task<IActionResult> UpdateAsync(Guid ReservationId,UpdateReservationDto dto)
        {
            var result = await ReservationAppService.UpdateAsync(ReservationId, dto);
            return Ok(result);
        }

        [Authorize(Roles = "Owner,Guest")]
        [HttpGet("reservations/view")]
        public async Task<IActionResult> ViewAsync([FromQuery] ReservationFilterDto dto)
        {
            if (User.IsInRole("Owner"))
            {
                var result = await ReservationAppService.ViewOwnerAsync(dto);
                return Ok(result);
            }

            var guestResult = await ReservationAppService.ViewGuestAsync(dto);
            return Ok(guestResult);
        }
        [Authorize]
        [HttpDelete("reservations/cancel")]
        public async Task<IActionResult> DeleteAsync([FromQuery]Guid ReservationId)
        {
            var result = await ReservationAppService.DeleteAsync(ReservationId);
            return Ok(result);
        }
    }
}
