using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class RoomRepository : IRoomRepository
    {
        private readonly HotelDbContext _context;
        private readonly RoomDomainService RoomDomainService;

        public RoomRepository(HotelDbContext context,RoomDomainService roomDomainService)
        {
            _context = context;
            RoomDomainService = roomDomainService;
        }
        public async Task AddRoomAsync(Room room)
        {
            await _context.Room.AddAsync(room);
            await _context.SaveChangesAsync();
        }

        public async Task CheckExistenceCreate(int RoomNumber, Guid HotelId)
        {
            var room = await _context.Room.FirstOrDefaultAsync(x => x.RoomNumber == RoomNumber && x.HotelId == HotelId);
            RoomDomainService.RoomAlreadyExists(room);
        }


        public async Task<Room> CheckExistenceUpdate(Guid RoomId, Guid HotelId)
        {
            var room = await _context.Room.FirstOrDefaultAsync(x => x.Id == RoomId && x.HotelId == HotelId );
            RoomDomainService.RoomNotFound(room);
            return room;
        }

        public async Task DeleteRoomAsync(Room room)
        {
            RoomDomainService.RoomAlreadyDeleted(room);
            room.IsDeleted = true;
            _context.Room.Update(room);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateRoomAsync(Room room)
        {
            _context.Room.Update(room);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Room>> ViewAsync(DateOnly Checkin, DateOnly CheckOut, Guid HotelId, int pageNumber, int pageSize)
        {
            var query = _context.Room
        .AsNoTracking()
        .Where(r => r.HotelId == HotelId)
        .Where(r => !_context.Reservations.Any(res =>
            res.RoomId == r.Id &&
            res.CheckIn < CheckOut &&
            res.CheckOut > Checkin &&
            res.Status != Domain.Shared.Enums.ReservationType.Confirmed
        ));
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var rooms = await query
                .OrderBy(r => r.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return rooms;
        }        
    }
}
