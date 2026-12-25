using AutoMapper;
using HotelManagement.Application.Contracts.DTOs;
using HotelManagement.Domain.Entities;
// İlgili DTO namespace'lerini kendi projene göre düzenle:
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User,UserDto>();

        CreateMap<Room,RoomDto>();

        CreateMap<Reservation, CreateReservationDto>();
        CreateMap<Reservation, UpdateReservationDto>();
        CreateMap<Reservation, ReservationDto>();

        CreateMap<Hotel, UpdateHotelDto>();
        CreateMap<Hotel,HotelDto>();

    }
}
