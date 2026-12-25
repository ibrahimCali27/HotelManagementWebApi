using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Entities
{
    public class Transaction
    {
        public Guid Id { get; set; }
        
        public Guid UserId { get; set; }
        public User User { get; set; }

        public decimal Price { get; set; }
        public decimal RemainingBalance { get; set; }
        public TransactionType Type { get; set; }
        public bool IsDeleted { get; set; }
    }
}
