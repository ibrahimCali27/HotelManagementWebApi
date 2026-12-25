using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using Microsoft.EntityFrameworkCore;
namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly HotelDbContext _context;
        private readonly UserDomainService userDomainService;
        private readonly ReservationDomainService reservationDomainService;
        public UserRepository(HotelDbContext context,UserDomainService userDomain, ReservationDomainService reservationDomain)
        {
            _context = context;
            userDomainService = userDomain;
            reservationDomainService = reservationDomain;
        }
        public async Task CheckBalanceApproval(decimal Price, User User)
        {
            _context.User.Update(User);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> CheckUserExists(string Email)
        {
            var existingUser = await _context.User
                .FirstOrDefaultAsync(x => x.Email == Email && x.IsDeleted == false) ;
            userDomainService.UserAlreadyExists(existingUser);

            return existingUser;
        }

        public async Task CreateUserAsync(User user)
        {

            _context.User.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(Guid UserId)
        {
            var user = await _context.User.FirstOrDefaultAsync(x => x.Id == UserId && x.IsDeleted == false);
            
            userDomainService.NullIncorrectInputs(user);
            return user; 
        }

        public async Task<User?> LoginUserGetAsync(string Email)
        {
            var user = await _context.User.FirstOrDefaultAsync(x => x.Email == Email && x.IsDeleted == false);
            userDomainService.UserNotFound(user);
            userDomainService.NullIncorrectInputs(user);
            return user;
        }

        public async Task UpdateAsync(User user)
        {
            _context.User.Update(user);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteByIdAsync(Guid id)
        {
            await _context.User.Where(x => x.Id == id).ExecuteDeleteAsync();
            await _context.SaveChangesAsync();
        }
        public async Task CheckDeleteConditionsAsync(Guid id)
        {
            var user = await _context.User.FirstOrDefaultAsync(x => x.Id == id && x.IsDeleted == false);
            userDomainService.UserNotFound(user);

            user.CheckBalance(user); 
            var hasReservations = await _context.Reservations.AnyAsync(x => x.UserId == id && x.IsDeleted == false);
            reservationDomainService.ReservationAlreadyExists(hasReservations);

            user.IsDeleted = true;
            await _context.SaveChangesAsync();

        }
    }
}
