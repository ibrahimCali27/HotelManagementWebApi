using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.DomainService
{
    public class HotelDomainService
    {
        public void HotelNotFound (Hotel hotel) { if (hotel == null) { throw new BusinessException(HotelDomainErrorCodes.HotelNotFound); } }
        public void HotelAlreadyExists(Hotel hotel)
        {
            if (hotel != null) { throw new BusinessException(HotelDomainErrorCodes.HotelAlreadyExists); }
        }
        
        public void HotelNotChanged (bool NotChanged) { if (NotChanged) throw new BusinessException(HotelDomainErrorCodes.HotelNotChanged); }
    }
}
