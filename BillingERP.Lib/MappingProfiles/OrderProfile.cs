using AutoMapper;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;

public class OrderProfile : Profile
{
    public OrderProfile()
    {
        CreateMap<Order, OrderDto>()
            .ForMember(dest => dest.CustomerName,
                opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustomerName : null))
            .ForMember(dest => dest.Items,
                opt => opt.MapFrom(src => src.Items));

        CreateMap<OrderDto, Order>()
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
