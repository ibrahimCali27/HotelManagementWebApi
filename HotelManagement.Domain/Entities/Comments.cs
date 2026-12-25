using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Entities
{
    public class Comments
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid HotelId { get; set; }
        public User User { get; set; }
        public Hotel Hotel { get; set; }
        
        public string Comment { get; set; }
        public int Point {  get; set; }
        public bool IsDeleted { get; set; }
    }
}
