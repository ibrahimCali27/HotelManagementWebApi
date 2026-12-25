using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.DomainService
{
    public class UserDomainService
    {
        public void UserNotFound(User user)
        {
            if (user == null) { throw new BusinessException(HotelDomainErrorCodes.UserNotFound); }
        }
        public void NullIncorrectInputs(User user)
        {
            {
                if (user.Email == null || user.PasswordHash == null) { throw new BusinessException(HotelDomainErrorCodes.IncorrectInputs); }
            }
        }
        public void UserIncorrectInput(User UserEntry, string Email, bool IsValid)
        {
            if (UserEntry.Email != Email || !IsValid)
            {
                throw new BusinessException(HotelDomainErrorCodes.IncorrectInputs);
            }
        }
        public void UpdateBalanceCheck(User UserUpdate, Room Room, decimal Price)
        {
            if (Room.Price > UserUpdate.Balance)
            {
                throw new BusinessException(HotelDomainErrorCodes.NotEnoughMoney);
            }
        }
        public void FineBalanceCheck(decimal Fine,decimal Balance) { if (Balance < Fine) throw new BusinessException(HotelDomainErrorCodes.NotEnoughMoney); }
        
        public void UserAlreadyExists(User User) {
            if (User != null)
            {
                throw new BusinessException(HotelDomainErrorCodes.UserAlreadyExists);
            }
        }
        
        public void UserNotOwner(Guid UserId,Guid OwnerID)
        {
            if(UserId != OwnerID) { throw new BusinessException(HotelDomainErrorCodes.UserNotOwner); }
        }
        public void UserNotChanged(bool NotChanged) { if (NotChanged) { throw new BusinessException(HotelDomainErrorCodes.UserNotChanged); } }
    }
}
