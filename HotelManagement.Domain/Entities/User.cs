using HotelManagement.Domain.Shared;
using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }  
        public string PasswordHash { get; set; } 
        public UserType Roles { get; set; }
        public decimal Balance { get; set; }
        public bool IsDeleted { get; set; }

        public ICollection<Reservation> Reservation { get; set; }
        public ICollection<Hotel> Hotel { get; set; }
        public ICollection<Transaction>Transaction { get; set; }
        public ICollection<Comments> Comments { get; set; }
        public void CheckBalance(User user)
        {
            if (user.Balance < 0)
            {
                throw new BusinessException(HotelDomainErrorCodes.NegativeBalance);
            }
        }
    }
}
