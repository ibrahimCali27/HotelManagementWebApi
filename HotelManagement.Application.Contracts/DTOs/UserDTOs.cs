using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.DTOs
{
    
        public class LoginDto
        {
            public string Email { get; set; }
            public string Password { get; set; }
        }
        public class CreateUserDto
        {
            public string FullName { get; set; }
            public string Surname { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public UserType Roles { get; set; }
        }
        public class UpdateUserDto
        {
            public string FullName { get; set; }
            public string Surname { get; set; }
            public string Password { get; set; }
            public UserType Roles { get; set; }
        }
        public class UpdateBalanceDto
        {
            public decimal Balance { get; set; }
        }
        
        //Output DTOs

    public class UserDto
    {
        public string FullName { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public decimal Balance { get; set; }
    }
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public UserDto UserDto { get; set; }
    }
}
