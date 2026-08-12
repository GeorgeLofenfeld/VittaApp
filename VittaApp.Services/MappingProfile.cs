using AutoMapper;
using VittaApp.Repository.DTO;
using VittaApp.Repository.Entities;

namespace VittaApp.Services
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ArrivalMoney, ArrivalMoneyDTO>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToString("dd.MM.yyyy")));
            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToString("dd.MM.yyyy")));
            CreateMap<Payment, PaymentDTO>();
        }
    }
}
