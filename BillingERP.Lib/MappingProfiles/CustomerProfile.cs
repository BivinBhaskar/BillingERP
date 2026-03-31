using AutoMapper;
using BillingERP.Lib.Models;
using BillingERP.Lib.Dtos;

namespace BillingERP.Lib.MappingProfiles
{
    public class CustomerProfile : Profile
    {
        public CustomerProfile()
        {
            CreateMap<Customer, CustomerDto>().ReverseMap();
        }
    }
}
