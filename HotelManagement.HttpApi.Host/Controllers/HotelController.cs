using HotelManagement.Application.AppService;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace HotelManagement.HttpApi.Host.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api")]
    public class HotelController : ControllerBase
    {
        private readonly IHotelAppService HotelAppService;
        public HotelController(IHotelAppService hotelAppService) { HotelAppService = hotelAppService; }
        [Authorize(Roles = "HotelOwner")]
        [HttpPost("hotel/create")]
        public async Task<IActionResult> CreateAsync(CreateHotelDto dto)
        {
            var result = await HotelAppService.CreateAsync(dto);

            return Ok(result);
        }
        [Authorize(Roles = "HotelOwner")]
        [HttpPut("hotel/{id}")]
        public async Task<IActionResult> UpdateAsync(UpdateHotelDto dto,Guid id)
        {
            var result = await HotelAppService.UpdateAsync(dto,id);
            return Ok(result);
        }
        [Authorize]
        [HttpGet("hotel/view")]
        public async Task<IActionResult> ViewAsync([FromQuery] ViewHotelDto dto)
        {
            var result = await HotelAppService.ViewAsync(dto);
            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("hotel/delete")]
        public async Task<IActionResult> DeleteAsync([FromQuery] Guid id)
        {
            var result = await HotelAppService.DeleteAsync(id);
            return Ok(result);
        }
    }
}
