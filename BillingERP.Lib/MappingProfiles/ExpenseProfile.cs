using AutoMapper;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;

public class ExpenseProfile : Profile
{
    public ExpenseProfile()
    {
        CreateMap<Expense, ExpenseDto>()
            .ForMember(d => d.VendorName,
                o => o.MapFrom(s => s.Vendor != null ? s.Vendor.VendorName : null))
            .ForMember(d => d.Items,
                o => o.MapFrom(s => s.Items))
            .ForMember(d => d.IsPostedToAccounts,
                o => o.MapFrom(s => s.IsPostedToAccounts));

        // UI → DB (editing)
        CreateMap<ExpenseDto, Expense>()
            .ForMember(d => d.Items, o => o.Ignore())
            .ForMember(d => d.IsPostedToAccounts, o => o.Ignore()); // 🔒 IMPORTANT

        CreateMap<Stock, StockDto>().ReverseMap();
    }
}
