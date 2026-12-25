using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.Contracts.DTOs
{
    public class TransactionDto
    {
        public double Price { get; set; }
        public string Type { get; set; }
    }
}
