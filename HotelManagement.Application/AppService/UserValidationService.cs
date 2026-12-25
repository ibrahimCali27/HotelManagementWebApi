using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;



namespace HotelManagement.Application.AppService
{
    public class UserValidationService( ICurrentUserService currentUser,
        IAuthorizationService? authorizationService = null)
    {
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        public ApiResult ValidateAdminAccess()
        {
            if (!_currentUser.IsAuthenticated || string.IsNullOrWhiteSpace(_currentUser.UserId))
            {
                return new ApiResult
                {
                    Success = false,
                    Code = "401",
                    Message = "Giriş yapmanız gerekiyor."
                    
                };
            }

            if (!_currentUser.IsInRole("Admin"))
                return new ApiResult
                {
                    Success = false,
                    Code = "403",
                    Message = "Bu işlem yalnızca Admin yetkisine açıktır."

                };

            return null;
        }
    }
}
