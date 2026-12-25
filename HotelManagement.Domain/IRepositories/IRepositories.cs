using HotelManagement.Domain.Entities;
using HotelManagement.Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Domain.IRepositories
{
    public interface IUserRepository
    {
        public Task<User?> GetByIdAsync(Guid UserId);
        public Task<User?> CheckUserExists(string Email);
        public Task CreateUserAsync(User user);
        public Task UpdateAsync(User user);
        public Task<User?> LoginUserGetAsync(string Email);
        public Task CheckBalanceApproval(decimal Price, User User);
    }

    public interface IHotelRepository
    {
        public Task CheckHotelNotExistsAsync(string Name, string City);
        public Task<Hotel> CheckHotelExistsAsync(Guid Id);
        public Task AddHotelAsync(Hotel hotel);
        public Task<Hotel> UpdateHotel(string City, string Name, string Type, Hotel hotel);
        public Task<List<Hotel>> ViewAsync(string city, DateOnly fromDate, DateOnly toDate);
        public Task UpdateAsync(Hotel hotel);
    }

    public interface IRoomRepository
    {
        public Task CheckExistenceCreate(int RoomNumber, Guid HotelId);
        public Task<Room> CheckExistenceUpdate(Guid RoomId, Guid HotelId);
        public Task AddRoomAsync(Room room);
        public Task UpdateRoomAsync(Room room);
        public Task DeleteRoomAsync(Room room);
        public Task<List<Room>> ViewAsync(DateOnly Checkin, DateOnly CheckOut, Guid HotelId, int pageNumber, int pageSize);

    }

    public interface IReservationRepository
    {
        public Task AddReservation(Reservation reservation);
        public Task UpdateReservation(Reservation reservation);
        public Task DeleteReservation(Reservation reservation);
        public Task ViewReservation();
        //public Task CheckBalance(decimal Balance,decimal Price,int RoomNumber,Guid HotelId);
        public Task CheckReservation(Guid RoomId,Guid HotelId);
        public Task<Reservation> GetReservationById(Guid ReservationId);
        public Task CheckConflict(Reservation reservation, DateOnly checkIn, DateOnly checkOut);
        public Task CheckConflictCreate(Guid RoomId, DateOnly checkIn, DateOnly checkOut);
        public Task CheckPersonCount(Room room, int personCount);
        Task<List<Reservation>> GetReservationGuest(
                User user,
                ReservationType? status,
                DateOnly? checkIn,
                DateOnly? checkOut,
                Guid? hotelId,
                int pageNumber,
                int pageSize);

            Task<List<Reservation>> GetReservationOwner(
                User user,
                ReservationType? status,
                DateOnly? checkIn,
                DateOnly? checkOut,
                Guid? hotelId,
                int pageNumber,
                int pageSize);
        
        Task CheckUpdatedBalance(Reservation reservation, DateOnly checkIn, DateOnly checkOut);
    }

    public interface ITransactionRepository
    {
        public Task AddTransaction(User user, Reservation reservation, TransactionType Type);
        public Task DepositTransaction(User user, decimal Price, TransactionType Type);
    }

    public interface ICommentRepository
    {
        public Task AddCommentAsync(Comments comments);
        public Task<int> GetCommentCount(Guid HotelId);
        public Task UpdateHotelPoint(int point, Guid hotelId, int commentCount);
        public Task<List<Comments>> ViewUser(User user);
        public Task<List<Comments>> ViewOwner(User user, Guid HotelId);
    }    
}
