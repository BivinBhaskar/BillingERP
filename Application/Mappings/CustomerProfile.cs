using BillingERP.Domain.Entities;
using BillingERP.Application.DTOs;
using AutoMapper;


namespace BillingERP.Application.Mappings
{
    public class CustomerProfile : Profile
{
    public CustomerProfile()
    {
        CreateMap<Customer, CustomerDto>().ReverseMap();
    }
}
}
