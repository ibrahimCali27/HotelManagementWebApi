using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.Domain.Shared.Enums;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly HotelDbContext _context;
        private readonly TransactionRepository TransactionRepository;
        private readonly ReservationDomainService reservationDomain;

        public ReservationRepository(HotelDbContext context,TransactionRepository transactionRepository,ReservationDomainService reservationDomainService)
        {
            _context = context;
            TransactionRepository = transactionRepository;
            reservationDomain = reservationDomainService;
        }
        public async Task AddReservation(Reservation reservation)
        {
            await _context.Reservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteReservation(Reservation reservation)
        {
            reservationDomain.ReservationAlreadyDeleted(reservation);
            reservation.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

        public Task UpdateReservation(Reservation reservation)
        {
            throw new NotImplementedException();
        }

        public Task ViewReservation()
        {
            throw new NotImplementedException();
        }
        public async Task CheckReservation(Guid RoomId, Guid HotelId)
        {
            var Reservations = await _context.Reservations.FirstOrDefaultAsync(x=>x.Status == Domain.Shared.Enums.ReservationType.Confirmed 
            && x.Room.Id == RoomId && x.HotelId == HotelId && x.IsDeleted == false);

        }
        public async Task CheckUpdatedBalance(Reservation reservation,DateOnly CheckIn,DateOnly CheckOut)
        {
            int FirstDayCount = reservation.CheckOut.DayNumber-reservation.CheckIn.DayNumber;
            int UpdatedDayCount = CheckOut.DayNumber - CheckIn.DayNumber;
            if (FirstDayCount > UpdatedDayCount) {}
            else if(UpdatedDayCount > FirstDayCount) { }

        }
        public async Task<Reservation> GetReservationById(Guid Id)
        {
           var reservation = await _context.Reservations
                .FirstOrDefaultAsync(r => r.Id == Id);
             return reservation; 
        }
        public async Task CheckConflict(Reservation reservation,DateOnly CheckIn,DateOnly CheckOut)
        {
            bool hasConflict = await _context.Reservations.AnyAsync(r =>
        r.Id != reservation.Id &&
        r.RoomId == reservation.RoomId &&
        (r.Status ==ReservationType.Confirmed)&&
        CheckIn < r.CheckOut &&
        CheckOut > r.CheckIn);
            reservationDomain.ReservationCantUpdate(hasConflict);
        }
        public async Task CheckConflictCreate(Guid RoomId, DateOnly CheckIn, DateOnly CheckOut)
        {
            bool hasConflict = await _context.Reservations.AnyAsync(r =>
        r.RoomId == RoomId &&
        (r.Status == ReservationType.Confirmed) &&
        CheckIn < r.CheckOut &&
        CheckOut > r.CheckIn);
            reservationDomain.ReservationCantCreate(hasConflict);
        }
        public async Task CheckPersonCount(Room room, int personCount)
        {
            int RoomPersonCount = room.Capacity;
            bool hasConflict = RoomPersonCount < personCount;
            reservationDomain.ReservationCantCreate(hasConflict);
        }
        public async Task<List<Reservation>> GetReservationGuest(
    User user,
    ReservationType? status,
    DateOnly? checkIn,
    DateOnly? checkOut,
    Guid? hotelId,
    int pageNumber,
    int pageSize)
        {
            var query = _context.Reservations
                .AsNoTracking()
                .Where(x => x.UserId == user.Id);

            query = ApplyFilters(query, status, checkIn, checkOut, hotelId);

            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            return await query
                .OrderBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<List<Reservation>> GetReservationOwner(
    User user,
    ReservationType? status,
    DateOnly? checkIn,
    DateOnly? checkOut,
    Guid? hotelId,
    int pageNumber,
    int pageSize)
        {
            var query = _context.Reservations
                .AsNoTracking()
                .Include(x => x.Hotel)
                .Where(r => _context.Hotel
                    .Any(h => h.Id == r.HotelId &&
                              h.OwnerId == user.Id));

            query = ApplyFilters(query, status, checkIn, checkOut, hotelId);

            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            return await query
                .OrderBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        private IQueryable<Reservation> ApplyFilters(
    IQueryable<Reservation> query,
    ReservationType? status,
    DateOnly? checkIn,
    DateOnly? checkOut,
    Guid? hotelId)
        {
            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (checkIn.HasValue)
                query = query.Where(x => x.CheckIn >= checkIn.Value);

            if (checkOut.HasValue)
                query = query.Where(x => x.CheckOut <= checkOut.Value);

            if (hotelId.HasValue)
                query = query.Where(x => x.HotelId == hotelId.Value);

            return query;
        }
    }
}
