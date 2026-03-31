using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;
using AutoMapper;

namespace BillingERP.Application.Mappings
{
    public class VendorProfile : Profile
    {
        public VendorProfile()
        {
            CreateMap<Vendor, VendorDto>().ReverseMap();
        }
    }
}
