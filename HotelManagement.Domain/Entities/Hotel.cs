using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Entities
{
    public class Hotel
    {
        public Guid Id { get; set; }

        public Guid OwnerId { get; set; }
        public User User { get; set; }

        public string Name { get; set; }
        public string City { get; set; }
        public string Type { get; set; }
        public int AveragePoint { get; set;  }
        public bool IsDeleted { get; set; }
        public ICollection<Reservation> Reservation { get; set; }
        public ICollection<Comments> Comments { get; set; }
        public ICollection<Room> Rooms { get; set; }
    }
}
