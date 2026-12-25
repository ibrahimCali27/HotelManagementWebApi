using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace HotelManagement.Application.Contracts.DTOs
{

        public class RoomDto
        {
            public int RoomNumber { get; set; }
            public int Capacity { get; set; }
            public RoomType RoomType { get; set; }
            public decimal Price { get; set; }
        }
        public class UpdateRoomDto : RoomDto { }
        public class CreateRoomDto : RoomDto { }
        public class CheckAvaliabilityDto
        {
            public DateOnly FromDate {  get; set; }
            public DateOnly ToDate { get; set; }
            public int PageNumber { get; set; } = 1;
            public int PageSize { get; set; } = 10;
        }
    
}
