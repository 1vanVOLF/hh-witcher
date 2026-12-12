using AutoMapper;
using hhWitcher.Core.Entities;
using hhWitcher.BusinessLogic.Models;

namespace hhWitcher.BusinessLogic.Mapper;

public class OrderBlProfile : Profile
{
    public OrderBlProfile()
    {
        CreateMap<Order, OrderModel>()
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Customer.Name))
            .ForMember(dest => dest.ExecutorName,
                opt => opt.MapFrom(src => src.Executor != null ? src.Executor.Name : null));

        CreateMap<CreateOrderModel, Order>();

        CreateMap<Review, ReviewModel>()
            .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Order.Customer.Name));
    }
}