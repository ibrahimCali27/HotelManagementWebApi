using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.Shared
{

    public class BookingRules
    {
        public const string SectionName = "BookingRules";
        public int CancellationWindowHours { get; set; }
        public decimal PercentageOfFine { get; set; }
    }
}
