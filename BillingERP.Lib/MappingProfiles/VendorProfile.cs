using AutoMapper;
using BillingERP.Lib.Models;
using BillingERP.Lib.Dtos;

namespace BillingERP.Lib.MappingProfiles
{
    public class VendorProfile : Profile
    {
        public VendorProfile()
        {
            CreateMap<Vendor, VendorDto>().ReverseMap();
        }
    }
}
