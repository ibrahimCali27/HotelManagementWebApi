using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.DomainService
{
    public class TransactionDomainService
    {
        public void NotEnoughMoney(User user,Room Room) { if (user.Balance < Room.Price) { throw new BusinessException(HotelDomainErrorCodes.NotEnoughMoney); } }
    }
}
