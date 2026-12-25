using HotelManagement.Domain.DomainService;
using HotelManagement.Domain.Entities;
using HotelManagement.Domain.IRepositories;
using HotelManagement.Domain.Shared;
using HotelManagement.EntityFrameworkCore.HotelDBContext;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.EntityFrameworkCore.Repository
{
    public class CommentRepository : ICommentRepository 
    {
        private readonly HotelDbContext _context;
        private readonly HotelDomainService hotelDomainService;
        

        public CommentRepository(HotelDbContext context,HotelDomainService hotelDomain,TransactionDomainService transactionDomainService)
        {
            _context = context;
            hotelDomainService = hotelDomain;
            
        }
        public async Task AddCommentAsync(Comments comment)
        {

            await _context.Comments.AddAsync(comment);
            _context.SaveChanges();
        }
        public async Task<int> GetCommentCount(Guid hotelId)
        {
            var hotel = await _context.Hotel
                .FirstOrDefaultAsync(x => x.Id == hotelId && x.IsDeleted == false);

            hotelDomainService.HotelNotFound(hotel);

            // Yeni yorum henüz DB'ye eklenmediyse mevcut yorum sayısı:
            var commentCount = await _context.Comments
                .CountAsync(c => c.HotelId == hotelId && c.IsDeleted == false);
            return commentCount;
        }
        public async Task UpdateHotelPoint(int point, Guid hotelId,int commentCount)
        {
            var hotel = await _context.Hotel
                .FirstOrDefaultAsync(x => x.Id == hotelId && x.IsDeleted == false);

            hotelDomainService.HotelNotFound(hotel);
            hotel.AveragePoint = (hotel.AveragePoint * commentCount + point) / (commentCount + 1);
            _context.Hotel.Update(hotel);
            await _context.SaveChangesAsync();
        }
        
        public async Task<List<Comments>> ViewOwner(User user, Guid HotelId)
        {
            var comments = _context.Comments.Where(x => x.UserId == user.Id && x.HotelId == HotelId && x.IsDeleted == false).ToListAsync();
            return await comments;
        }

        public async Task<List<Comments>> ViewUser(User user)
        {
            var comments = _context.Comments.Where(x=>x.UserId == user.Id && x.IsDeleted == false).ToListAsync();
            return await comments;
        }
    }
}
