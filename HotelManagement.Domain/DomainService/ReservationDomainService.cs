using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelManagement.Domain.DomainService
{
    public class ReservationDomainService
    {
        public void ReservationNotExist(Reservation reservation) {
            if (reservation == null)
                throw new BusinessException(HotelDomainErrorCodes.ReservationNotExist);
        }
        
        public void ReservationFineCantUpdate(User user,decimal Fine){
            if (user.Balance < Fine)
            {
                throw new BusinessException(HotelDomainErrorCodes.ReservationCantUpdate);
            }
        }
        public void ReservationCantUpdate(bool hasConflict) { if (hasConflict) { throw new BusinessException(HotelDomainErrorCodes.ReservationCantUpdate); } }
        public void ReservationDatesFaulty(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate <= fromDate)
                throw new BusinessException(HotelDomainErrorCodes.ReservationDatesFaulty);
        }
        public void ReservationCantCreate(bool hasConflict) { if (hasConflict) { throw new BusinessException(HotelDomainErrorCodes.ReservationCantCreate); } }

        public void ReservationAlreadyExists (bool hasReservations) { if (hasReservations) throw new BusinessException(HotelDomainErrorCodes.ReservationAlreadyExists); }
        public void ReservationAlreadyDeleted(Reservation reservation) { if (reservation.IsDeleted) throw new BusinessException(HotelDomainErrorCodes.ReservationNotExist); }
    }
}
