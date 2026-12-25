using HotelManagement.Application.Contracts;
using HotelManagement.Application.Contracts.Interfaces;
using HotelManagement.EntityFrameworkCore.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelManagement.Application.AppService
{
    public class BackgroundAppService(BackgroundRepository backgroundRepository) : IBackgroundAppService
    {
        private readonly BackgroundRepository _backgroundRepository = backgroundRepository;
        public async Task<ApiResult> ReservationBackgroundUpdate()
        {
            await _backgroundRepository.ReservationBackgroundUpdate();
            return new ApiResult
            {
                Success = true,
                Message = "Rezervasyonlar güncellendi."
            };
        }
        
    }
   
}
