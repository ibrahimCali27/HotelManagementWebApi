using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.Domain.Shared.Enums;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly HotelDbContext _context;
        private readonly IOptionsSnapshot<BookingRules> Options;
        private readonly TransactionDomainService transactionDomain;
        private readonly ReservationDomainService reservationDomain;

        public TransactionRepository(HotelDbContext context, IOptionsSnapshot<BookingRules> options,TransactionDomainService transactionDomainService,
            ReservationDomainService reservationDomainService)
        {
            _context = context;
            Options = options;
            transactionDomain = transactionDomainService;
            reservationDomain = reservationDomainService;
        }

        public async Task AddTransaction(User user, Reservation reservation, TransactionType Type)
        {
            var hotel = await _context.Hotel.Include(x => x.Reservation).FirstOrDefaultAsync(x => x.Id == reservation.HotelId);
            var owner = await _context.User.FirstOrDefaultAsync(x => x.Id == hotel.OwnerId);
            var room = await _context.Room
    .FirstOrDefaultAsync(r => r.Id == reservation.RoomId);
            switch (Type)
            {
                case TransactionType.Payment:
                    {
                        transactionDomain.NotEnoughMoney(user, reservation.Room);
                        user.Balance = user.Balance - reservation.Room.Price;
                        owner.Balance = owner.Balance + reservation.Room.Price;
                        var transaction = new Transaction
                        {
                            UserId = user.Id,
                            Price = reservation.Room.Price,
                            Type = Type,
                            RemainingBalance = user.Balance
                        };
                        await _context.Transaction.AddAsync(transaction);
                        await _context.SaveChangesAsync();
                        Log.ForContext("Service", nameof(TransactionRepository))
               .ForContext("Method", nameof(AddTransaction))
               .Warning(
                   "Rezervasyon ödendi. ReservationId: {ReservationId}, RoomPrice: {reservation.Room.Price}",
                   reservation.Id,
                   reservation.Room.Price);
                    }
                    break;
                case TransactionType.Refund:
                    {
                        owner.Balance = owner.Balance - reservation.Room.Price;
                        var transaction = new Transaction
                        {
                            UserId = user.Id,
                            Price = reservation.Room.Price,
                            Type = Type,
                            RemainingBalance = user.Balance
                        };
                        await _context.Transaction.AddAsync(transaction);
                        await _context.SaveChangesAsync();
                        Log.ForContext("Service", nameof(TransactionRepository))
               .ForContext("Method", nameof(AddTransaction))
               .Warning(
                   "Rezervasyon ücreti iade edildi. ReservationId: {ReservationId}, RoomPrice: {reservation.Room.Price}",
                   reservation.Id,
                   reservation.Room.Price);
                    }
                    break;
                case TransactionType.Fine:
                    {
                        decimal Fine = (room.Price / 100 * Options.Value.PercentageOfFine);
                        reservationDomain.ReservationFineCantUpdate(user, Fine);
                        user.Balance = user.Balance - (reservation.Room.Price / 100 * Options.Value.PercentageOfFine);
                        owner.Balance = owner.Balance + (reservation.Room.Price / 100 * Options.Value.PercentageOfFine);
                        var transaction = new Transaction
                        {
                            UserId = user.Id,
                            Price = reservation.Room.Price,
                            Type = Type,
                            RemainingBalance = user.Balance
                        };
                        await _context.Transaction.AddAsync(transaction);
                        await _context.SaveChangesAsync();
                        Log.ForContext("Service", nameof(TransactionRepository))
               .ForContext("Method", nameof(AddTransaction))
               .Warning(
                   "Ceza kesildi. ReservationId: {ReservationId}, RoomPrice: {reservation.Room.Price}",
                   reservation.Id,
                   reservation.Room.Price / 100 * Options.Value.PercentageOfFine);
                    }
                    break;
   
            default: { break; }
        }
    } 
        public async Task DepositTransaction(User user, decimal Price,TransactionType Type)
        {
                    user.Balance += Price;
                    var transaction = new Transaction
                    {
                        UserId = user.Id,
                        Price = Price,
                        Type = Type,
                        RemainingBalance = user.Balance,
                        IsDeleted = false
                    };
                    await _context.Transaction.AddAsync(transaction);
                
            Log.ForContext("Service", nameof(TransactionRepository)).ForContext("Method", nameof(DepositTransaction)).Warning(
           "Bakiye eklendi. transactionId: {transactionId}, Price: {Price}",transaction.Id,Price);
            await _context.SaveChangesAsync();
        }
    }
}
