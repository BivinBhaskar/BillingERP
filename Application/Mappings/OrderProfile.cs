using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;
public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderDto>()
    .ForMember(dest => dest.CustomerName,
        opt => opt.MapFrom(src => src.Customer.CustomerName))
    .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

        CreateMap<OrderDto, Order>()
            .ForMember(dest => dest.Customer, opt => opt.Ignore())
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName,
                opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : null))
            .ReverseMap();

        CreateMap<OrderItemDto, OrderItem>().ReverseMap();

        CreateMap<Invoice, InvoiceDto>()
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Order.Customer.CustomerName))
            .ForMember(dest => dest.Items,
                opt => opt.MapFrom(src => src.Order.Items));
    }
}