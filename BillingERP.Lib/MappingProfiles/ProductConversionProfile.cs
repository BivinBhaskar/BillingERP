using AutoMapper;
using BillingERP.Lib.Models;
using BillingERP.Lib.Dtos;

namespace BillingERP.Lib.MappingProfiles
{
    public class ProductConversionProfile : Profile
    {
        public ProductConversionProfile()
        {
            CreateMap<ProductConversion, ProductConversionDto>().ReverseMap();
        }
    }
}
