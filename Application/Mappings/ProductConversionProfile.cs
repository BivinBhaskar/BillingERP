using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;

namespace BillingERP.Application.Mappings
{
    public class ProductConversionProfile : Profile
    {
        public ProductConversionProfile()
        {
            CreateMap<ProductConversion, ProductConversionDto>().ReverseMap();
        }
    }
}
