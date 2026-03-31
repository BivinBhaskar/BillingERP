//using AutoMapper;
//using BillingERP.Lib.Dtos;
//using BillingERP.Lib.Models;

//public class ProductProfile : Profile
//{
//    public ProductProfile()
//    {
//        CreateMap<Product, ProductDto>().ReverseMap();
//        CreateMap<ProductVariant, ProductVariantDto>().ReverseMap();
//    }
//}
using AutoMapper;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;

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
