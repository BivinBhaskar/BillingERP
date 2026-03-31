using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;


public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<OrderDto, Order>()
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustomerName : null))
            .ForMember(dest => dest.Items,
                opt => opt.MapFrom(src => src.Items));

        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.Customer, opt => opt.Ignore())
            .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items))
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());

        CreateMap<OrderItem, OrderItemDto>()
            .ForMember(dest => dest.ProductName,
                opt => opt.MapFrom(src => src.Product != null ? src.Product.Name : null))
            .ReverseMap();

        CreateMap<Invoice, InvoiceDto>()
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Order.Customer.CustomerName))
            .ForMember(dest => dest.Items,
                opt => opt.MapFrom(src => src.Order.Items));
    }
}
