using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class HotelRepository : IHotelRepository
    {
        private readonly HotelDbContext _context;
        private readonly HotelDomainService hotelDomain;
        private readonly ReservationDomainService reservationDomain;

        public HotelRepository(HotelDbContext context,HotelDomainService hotelDomainService,ReservationDomainService reservationDomainService)
        {
            _context = context;
            hotelDomain = hotelDomainService;
            reservationDomain = reservationDomainService;
        }
        public async Task CheckHotelNotExistsAsync(string Name, string City)
        {
            var hotel = await _context.Hotel
                 .FirstOrDefaultAsync(x => x.City == City && x.Name == Name && x.IsDeleted == true);

            hotelDomain.HotelAlreadyExists(hotel);
        }
        public async Task<Hotel> CheckHotelExistsAsync(Guid Id)
        {
            var hotel = await _context.Hotel
                 .FirstOrDefaultAsync(x => x.Id == Id && x.IsDeleted == false);

            hotelDomain.HotelNotFound(hotel);
            return hotel;
        }
        public async Task<Hotel> UpdateHotel(string City,string Name,string Type, Hotel hotel)
        {
            var NotUpdated = (hotel.City == City && hotel.Type == Type && hotel.Name == Name);
            hotelDomain.HotelNotChanged(NotUpdated);
            hotel.City = City; 
            hotel.Type = Type; 
            hotel.Name = Name;
            await _context.SaveChangesAsync();
            return hotel;
        }
        public async Task AddHotelAsync(Hotel hotel)
        {
            await _context.Hotel.AddAsync(hotel);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Hotel>> ViewAsync(string city, DateOnly fromDate, DateOnly toDate)
        {
            reservationDomain.ReservationDatesFaulty(fromDate, toDate);

            var normalizedCity = city.Trim().ToLower();

            var availableHotels = await _context.Hotel
    .Where(h =>
        !h.IsDeleted &&
        h.City.ToLower() == normalizedCity &&
        h.Rooms.Any(room =>
            !room.IsDeleted &&
            !room.Reservation.Any(r =>
                !r.IsDeleted &&
                r.Status != Domain.Shared.Enums.ReservationType.Cancelled &&
                fromDate < r.CheckOut &&
                toDate > r.CheckIn)))
    .ToListAsync();

            return availableHotels;
        }
        public async Task UpdateAsync(Hotel hotel)
        {
            _context.Update(hotel);
            await _context.SaveChangesAsync();
        }
    }
}
