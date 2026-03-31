using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;

namespace BillingERP.Application.Mappings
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
