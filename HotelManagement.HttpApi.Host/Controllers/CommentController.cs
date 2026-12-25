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
    public class CommentController :ControllerBase
    {
        private readonly CommentAppService CommentAppService;

        public CommentController(CommentAppService commentAppService) { CommentAppService = commentAppService; }

        [Authorize(Roles ="Guest")]
        [HttpPost("hotels/{HotelId}/comment-create")]
        public async Task<IActionResult> CreateAsync(CommentDto dto,Guid HotelId)
        {
            var result = await CommentAppService.CreateAsync(dto,HotelId);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("hotels/comments")]
        public async Task<IActionResult> ViewAsync(
            [FromQuery] Guid? hotelId)
        {
            var isOwner = User.IsInRole("HotelOwner");

            if (hotelId.HasValue && hotelId.Value != Guid.Empty)
            {
                if (!isOwner)
                {
                    return Forbid();
                }

                // Verify that the current user owns hotelId.Value before returning owner comments
                var result = await CommentAppService.ViewOwnerAsync(hotelId.Value);
                return Ok(result);
            }

            var guestResult = await CommentAppService.ViewGuestAsync();
            return Ok(guestResult);
        }
    }
}
