//using AutoMapper;
//using BillingERP.DL.Entities;
//using BillingERP.Lib.Dtos;

//namespace BillingERP.Lib.MappingProfiles
//{
//    public class AccountingProfile : Profile
//    {
//        public AccountingProfile()
//        {
//            // Account groups & accounts
//            CreateMap<AccountGroup, AccountGroupDto>()
//                .ForMember(dst => dst.Accounts, opt => opt.MapFrom(src => src.Accounts))
//                .ReverseMap();

//            CreateMap<Account, AccountDto>()
//                .ForMember(dst => dst.AccountGroup, opt => opt.MapFrom(src => src.AccountGroup))
//                .ReverseMap();

//            // Voucher types & voucher
//            CreateMap<VoucherType, VoucherTypeDto>().ReverseMap();

//            CreateMap<Voucher, VoucherDto>()
//                .ForMember(dst => dst.VoucherType, opt => opt.MapFrom(src => src.VoucherType))
//                .ForMember(dst => dst.JournalEntries, opt => opt.MapFrom(src => src.JournalEntries))
//                .ReverseMap();

//            // Journal entries & lines
//            CreateMap<JournalEntry, JournalEntryDto>()
//                .ForMember(dst => dst.JournalLines, opt => opt.MapFrom(src => src.JournalLines))
//                .ReverseMap();

//            CreateMap<JournalLine, JournalLineDto>().ReverseMap();

//            // Optional: flattening helpers if you prefer
//            // e.g. map Account.AccountCode -> AccountDto.AccountCode automatically (default)
//        }
//    }
//}
using AutoMapper;
using BillingERP.DL.Entities;
using BillingERP.Lib.Dtos;

namespace BillingERP.Lib.MappingProfiles
{
    public class AccountingProfile : Profile
    {
        public AccountingProfile()
        {
            // =========================
            // Account Groups & Accounts
            // =========================

            CreateMap<AccountGroup, AccountGroupDto>();

            CreateMap<Account, AccountDto>();

            // =========================
            // Voucher Types
            // =========================

            CreateMap<VoucherType, VoucherTypeDto>();

            // =========================
            // Voucher (1–1 Journal)
            // =========================

            CreateMap<Voucher, VoucherDto>()
                .ForMember(d => d.VoucherType,
                    o => o.MapFrom(s => s.VoucherType))
                .ForMember(d => d.JournalEntry,
                    o => o.MapFrom(s => s.JournalEntry));

            // =========================
            // Journal Entry
            // =========================

            CreateMap<JournalEntry, JournalEntryDto>()
                .ForMember(d => d.JournalLines,
                    o => o.MapFrom(s => s.JournalLines));

            // =========================
            // Journal Lines (Day Book)
            // =========================

            CreateMap<JournalLine, JournalLineDto>()
                .ForMember(d => d.AccountCode,
                    o => o.MapFrom(s => s.Account != null ? s.Account.AccountCode : string.Empty))
                .ForMember(d => d.AccountName,
                    o => o.MapFrom(s => s.Account != null ? s.Account.Name : string.Empty))
                .ForMember(d => d.VoucherNo,
                    o => o.MapFrom(s =>
                        s.JournalEntry != null && s.JournalEntry.Voucher != null
                            ? s.JournalEntry.Voucher.VoucherNo
                            : null))
                .ForMember(d => d.SourceModule,
                    o => o.MapFrom(s =>
                        s.JournalEntry != null && s.JournalEntry.Voucher != null
                            ? s.JournalEntry.Voucher.SourceModule
                            : null));
        }
    }
}
