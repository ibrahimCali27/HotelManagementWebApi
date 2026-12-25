using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.DTOs
{
        public class HotelDto
        {
            public string Name { get; set; }
            public string City { get; set; }
            public string Type { get; set; }

        }
        public class UpdateHotelDto : HotelDto
        {

        }
    public class CreateHotelDto : HotelDto { }

    public class ViewHotelDto
    {
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
        public string City { get; set; }

    }
}
