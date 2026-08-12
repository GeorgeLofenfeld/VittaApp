using AutoMapper;
using VittaApp.Repository.DTO;
using VittaApp.Repository.Entities;

namespace VittaApp.Services
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ArrivalMoney, ArrivalMoneyDTO>();
            CreateMap<Payment, PaymentDTO>();
            CreateMap<Order, OrderDTO>();
        }
    }
}
