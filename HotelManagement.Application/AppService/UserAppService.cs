using AutoMapper;
using FluentValidation;
using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.Repository;
using HotelManagement.Application.AppService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;



namespace HotelManagement.Application.AppService
{

    public class UserAppService(UserRepository userRepository, IJWTAppService jwtService, ILogger<UserAppService> logger, IHttpContextAccessor httpContextAccessor,
        IValidator<CreateUserDto> UserCreateValidator, IValidator<UpdateUserDto> UserUpdateValidator, IValidator<LoginDto> UserLoginValidator, IValidator<UpdateBalanceDto> BalanceUpdateValidator,
        UserDomainService userDomainService, CurrentUserService currentUser, UserValidationService userValidationRepository,IMapper mapper,TransactionRepository transactionRepository,
        IAuthorizationService? authorizationService = null) : IUserAppService
    {
        private readonly IJWTAppService _jwtService = jwtService;
        private readonly ILogger<UserAppService> _logger = logger;
        private readonly UserRepository _userRepository = userRepository;
        private readonly IValidator<CreateUserDto> _UserCreateValidator = UserCreateValidator;
        private readonly IValidator<UpdateBalanceDto> BalanceUpdateValidator = BalanceUpdateValidator;
        private readonly IValidator<UpdateUserDto> _UserUpdateValidator = UserUpdateValidator;
        private readonly IValidator<LoginDto> _loginValidator = UserLoginValidator;
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private readonly UserDomainService _UserDomainService = userDomainService;
        private readonly ICurrentUserService _currentUser = currentUser;
        private readonly IAuthorizationService? _authorizationService = authorizationService;
        private readonly UserValidationService UserValidationRepository = userValidationRepository;
        private readonly IMapper Mapper = mapper;
        private readonly TransactionRepository TransactionRepository = transactionRepository;
        public async Task<ApiResults<AuthResponseDto>> CreateAsync(CreateUserDto dto)
        {
            var validationResult = await _UserCreateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var existingUser = await _userRepository.CheckUserExists(dto.Email);
            _UserDomainService.UserAlreadyExists(existingUser);
            var user = new User
            {
                FullName = dto.FullName,
                Surname = dto.Surname,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Roles = dto.Roles,
                Balance = 0
            };

            await _userRepository.CreateUserAsync(user);
            var userDto = mapper.Map<UserDto>(user);
            var token = _jwtService.GenerateToken(user);

            return new ApiResults<AuthResponseDto>
            {
                Success = true,
                Message = "Kullanıcı başarıyla oluşturuldu.",
                Data = new AuthResponseDto
                {
                    Token = token,
                    UserDto = userDto
                }
            };
        }

        public async Task<ApiResults<UserDto>> UpdateAsync(UpdateUserDto dto)
        {
            var validationResult = await _UserUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            var userID = _currentUser.GetRequiredUserId();
            var user = await _userRepository.GetByIdAsync(userID);
            _UserDomainService.UserNotFound(user);

            bool samePassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            var NotChanged = user.FullName == dto.FullName &&
                            user.Surname == dto.Surname &&
                            samePassword;
            _UserDomainService.UserNotChanged(NotChanged);
            if (!samePassword)
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            await _userRepository.UpdateAsync(user);
            var UserDto = mapper.Map<UserDto>(user);
            return new ApiResults<UserDto>
            {
                Success = true,
                Message = "Kullanıcı başarıyla güncellendi.",
                Data = UserDto
            };
        }

        public async Task<ApiResults<UserDto>> UpdateBalanceAsync(UpdateBalanceDto dto)
        {
            var validationResult = await BalanceUpdateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            Guid UserId = _currentUser.GetRequiredUserId();
            var User = await _userRepository.GetByIdAsync(UserId);
            _UserDomainService.UserNotFound(User);
            await TransactionRepository.DepositTransaction(User,dto.Balance,Domain.Shared.Enums.TransactionType.Deposit);
            var UserDto = mapper.Map<UserDto>(User);
            return new ApiResults<UserDto>
            {
                Success = true,
                Message = "Bakiye eklenmiştir.",
                Data = UserDto
            };
        }
        public async Task<ApiResults<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var validationResult = await _loginValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var user = await _userRepository.LoginUserGetAsync(dto.Email);

            _UserDomainService.UserNotFound(user);

            bool validPassword = BCrypt.Net.BCrypt.Verify(
                dto.Password,
                user.PasswordHash);
            userDomainService.UserIncorrectInput(user,dto.Email,validPassword);

            var token = _jwtService.GenerateToken(user);
            var userDto = mapper.Map<UserDto>(user);
            return new ApiResults<AuthResponseDto>
            {
                Success = true,
                Message = "Başarıyla giriş yapıldı.",
                Data = new AuthResponseDto
                {
                    Token = token,
                    UserDto = userDto
                }
            };
        }
        public async Task<ApiResult> DeleteUserAsync(Guid id)
        {
            await _userRepository.CheckDeleteConditionsAsync(id);
            await _userRepository.DeleteByIdAsync(id);
            return new ApiResult
            {
                Success = true,
                Message = "Kullanıcı başarıyla silindi."
            };

        }
    }
}
