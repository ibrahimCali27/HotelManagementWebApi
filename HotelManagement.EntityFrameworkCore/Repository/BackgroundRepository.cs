using HotelManagement.EntityFrameworkCore.HotelDBContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class BackgroundRepository
    {
        private readonly HotelDbContext _context;
        private readonly TransactionRepository TransactionRepository;

        public BackgroundRepository(HotelDbContext context, TransactionRepository transactionRepository)
        {
            _context = context;
            TransactionRepository = transactionRepository;
        }
        public async Task ReservationBackgroundUpdate()
        {
            var reservations = _context.Reservations.Where(x=>x.Status == Domain.Shared.Enums.ReservationType.Confirmed).ToList();
            foreach (var reservation in reservations) 
            {
                if(reservation.CheckOut <= DateOnly.FromDateTime(DateTime.Now)) { reservation.Status = Domain.Shared.Enums.ReservationType.Completed; }
            }
            _context.SaveChanges();
        }
    }
}
