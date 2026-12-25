using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.DTOs
{

        public class CreateReservationDto
        {
            public int PersonCount { get; set; }
            public DateOnly CheckIn { get; set; }
            public DateOnly CheckOut { get; set; }
        }
        public class UpdateReservationDto
        {
            public int PersonCount { get; set; }
            public DateOnly CheckIn { get; set; }
            public DateOnly CheckOut { get; set; }
        }
        public class ReservationDto
    {
        public int PersonCount { get; set; }
        public DateOnly CheckIn { get; set; }
        public DateOnly CheckOut { get; set; }
        public decimal Payment { get; set; }
        public ReservationType Status { get; set; }
    }

    public class ReservationFilterDto
    {
        public ReservationType? Status { get; set; }

        public DateOnly? CheckIn { get; set; }

        public DateOnly? CheckOut { get; set; }

        public Guid? HotelId { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
