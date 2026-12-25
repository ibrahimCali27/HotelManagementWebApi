using HotelManagement.Domain.Shared;
using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Entities
{
    public class Reservation
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid HotelId { get; set; }
        public Guid RoomId { get; set; }
        public User User { get; set; }
        public Hotel Hotel { get; set; }
        public Room Room { get; set; }

        public int PersonCount { get; set; }
        public DateOnly CheckIn {  get; set; }
        public DateOnly CheckOut { get; set; }
        public ReservationType Status { get; set; }
        public bool IsDeleted { get; set; }

        public void CheckDates(DateOnly checkIn, DateOnly checkOut)
        {
            if (checkOut < checkIn) { throw new BusinessException(HotelDomainErrorCodes.ReservationDatesFaulty); }
        }
    }
}
