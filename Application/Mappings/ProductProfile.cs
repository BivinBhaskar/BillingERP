using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;

namespace BillingERP.Application.Mappings
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.Quantity,
                           opt => opt.MapFrom(src => src.Variants.Sum(v => v.Quantity)));

            CreateMap<ProductDto, Product>()
                .ForMember(dest => dest.Variants, opt => opt.Ignore()); // handled manually

            CreateMap<ProductVariant, ProductVariantDto>().ReverseMap();
        }
    }
}