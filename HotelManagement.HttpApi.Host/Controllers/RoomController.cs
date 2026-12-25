using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace HotelManagement.HttpApi.Host.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomAppService roomAppService;
        public RoomController(IRoomAppService roomApp) { roomAppService = roomApp; }

        [Authorize(Roles ="HotelOwner")]
        [HttpPost("hotels/{Id}/create-room")]
        public async Task<IActionResult> CreateAsync(CreateRoomDto dto,Guid Id)
        {
            var result = await roomAppService.CreateAsync(dto,Id);
            return Ok(result);
        }

        [Authorize(Roles = "HotelOwner")]
        [HttpPut("hotels/{Id}/{RoomId}/update-room")]
        public async Task<IActionResult> UpdateAsync(UpdateRoomDto dto, Guid Id,Guid RoomId)
        {
            var result = await roomAppService.UpdateAsync(dto, Id,RoomId);
            return Ok(result);
        }
        [Authorize]
        [HttpGet("hotel/check")]
        public async Task<IActionResult> ViewAsync(CheckAvaliabilityDto dto, [FromQuery] Guid HotelId)
        {
            var Result = await roomAppService.ViewAsync(dto, HotelId);
            return Ok(Result);
        }
        [Authorize(Roles = "HotelOwner")]
        [HttpDelete("hotels/{Id}/{RoomId}")]
        public async Task<IActionResult> DeleteAsync(Guid Id, Guid RoomId)
        {
            var result = await roomAppService.DeleteAsync(Id,RoomId);
            return Ok(result);
        }
    }
}
