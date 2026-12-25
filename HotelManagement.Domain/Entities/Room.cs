using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Entities
{
    public class Room
    {
        public Guid Id { get; set; }

        public Guid HotelId { get; set; }
        public Hotel Hotel { get; set; }

        public int RoomNumber { get; set; }
        public int Capacity { get; set; }
        public RoomType RoomType { get; set; }
        public decimal Price { get; set; }
        public bool IsOccupied { get; set; }
        public bool IsDeleted { get; set; }
        public ICollection<Reservation> Reservation { get; set; }

        public decimal CalculatePrice(int NightCount)
        {
            decimal price = Price * NightCount;
            return price;
        }

    }
    
}
