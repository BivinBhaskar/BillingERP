using AutoMapper;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;

namespace BillingERP.BL.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // ✅ Payment Mapping (with joined fields)
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustomerName : null))
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier != null ? src.Supplier.VendorName : null))
                .ForMember(dest => dest.InvoiceNo, opt => opt.MapFrom(src => src.Invoice != null ? src.Invoice.InvoiceNo : null))
                .ReverseMap();

            CreateMap<Payment, DailyIncomeDto>()
               .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.PaymentDate.Date))
               .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.Amount))
               .ReverseMap();
        }
    }
}
