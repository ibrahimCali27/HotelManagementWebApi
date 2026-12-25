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
    public class BackGroundController : ControllerBase
    {
        
        private readonly BackgroundAppService backgroundAppService;

        public BackGroundController(BackgroundAppService BackgroundAppService, ICurrentUserService userAppService)
        {
            backgroundAppService = BackgroundAppService;
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("system/reservation/update")]
        public async Task<IActionResult> UpdateAsync()
        {
            var result = await backgroundAppService.ReservationBackgroundUpdate();
            return Ok(result);
        }
    }
}
