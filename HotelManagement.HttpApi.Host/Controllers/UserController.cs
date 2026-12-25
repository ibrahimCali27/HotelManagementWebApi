using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HotelManagement.HttpApi.Host.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api")]
    public class UserController : ControllerBase
    {
        private readonly IUserAppService UserAppService;
        public UserController(IUserAppService userAppService) { UserAppService =userAppService ; }
        [AllowAnonymous]
        [HttpPost("auth/register")]
        public async Task<IActionResult> CreateAsync(CreateUserDto dto)
        {
            var result = await UserAppService.CreateAsync(dto);

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("auth/login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await UserAppService.LoginAsync(dto);
            if (result == null)
            {
                return Unauthorized(new
                {
                    Message = "Geçersiz e-posta veya şifre."
                });
            }
            return Ok(result);
        }
        [Authorize]
        [HttpPut("users/me")]
        public async Task<IActionResult> UpdateUserAsync(UpdateUserDto dto)
        {
            var result = await UserAppService.UpdateAsync(dto);

            return Ok(result);
        }
        [Authorize]
        [HttpPut("users/me/balance")]
        public async Task<IActionResult> UpdateBalanceAsync(UpdateBalanceDto dto)
        {

            var result = await UserAppService.UpdateBalanceAsync(dto);

            return Ok(result);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUserAsync(Guid id)
        {
            var result = await UserAppService.DeleteUserAsync(id);
            return Ok(result);
        }
    }
}
