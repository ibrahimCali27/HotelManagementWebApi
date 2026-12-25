using HotelManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static System.Net.WebRequestMethods;

namespace HotelManagement.EntityFrameworkCore.HotelDBContext
{
    public class HotelDbContext(DbContextOptions<HotelDbContext> options) : DbContext(options)
    {
        public DbSet<User> User { get; set; }
        public DbSet<Hotel> Hotel { get; set; }
        public DbSet<Transaction> Transaction { get; set; }
        public DbSet<Room> Room { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Comments> Comments { get; set; }  
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HotelDbContext).Assembly);
        }
    }
}