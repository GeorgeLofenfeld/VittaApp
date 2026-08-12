using AutoMapper;
using System.Globalization;
using VittaApp.Repository.DTO;
using VittaApp.Repository.Entities;

namespace VittaApp.Services
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Payment, PaymentDTO>();

            CreateMap<ArrivalMoney, ArrivalMoneyDTO>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToString("dd.MM.yyyy")));
            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date.ToString("dd.MM.yyyy")));


            CreateMap<PaymentDTO, Payment>()
                .ForMember(dest => dest.Order, opt => opt.MapFrom((src, dest) =>
                {
                    int.TryParse(src.Order, out int order);
                    return order;
                }));
            CreateMap<PaymentDTO, Payment>()
                .ForMember(dest => dest.ArrivalMoney, opt => opt.MapFrom((src, dest) =>
                {
                    int.TryParse(src.ArrivalMoney, out int arrivalMoney);
                    return arrivalMoney;
                }));
            CreateMap<PaymentDTO, Payment>()
               .ForMember(dest => dest.PaymentSum, opt => opt.MapFrom((src, dest) =>
               {
                   decimal.TryParse(src.PaymentSum, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal paymentSum);
                   return paymentSum;
               }));
        }
    }
}
