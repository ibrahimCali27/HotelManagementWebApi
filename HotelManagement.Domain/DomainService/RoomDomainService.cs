using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.DomainService
{
    public class RoomDomainService
    {
        public void RoomNotFound(Room room) { if (room == null || room.IsDeleted) { throw new BusinessException(HotelDomainErrorCodes.RoomNotFound); } }
        public void RoomAlreadyExists (Room room){ if (room != null && !room.IsDeleted) { throw new BusinessException(HotelDomainErrorCodes.RoomAlreadyExists); } }
        public void RoomAlreadyDeleted (Room room){ if (room.IsDeleted) { throw new BusinessException(HotelDomainErrorCodes.RoomAlreadyDeleted); } }
        public void RoomNotChanged (bool NotChanged){}
    }
}
