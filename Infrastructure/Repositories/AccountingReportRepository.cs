using BillingERP.Domain.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Infrastructure.Persistence;
using BillingERP.Application.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class AccountingReportRepository : IAccountingReportRepository
    {
        private readonly BillingContext _db;

        public AccountingReportRepository(BillingContext db)
        {
            _db = db;
        }

        public async Task<List<JournalLine>> DayBookAsync(DateTime date)
        {
            return await _db.JournalLines
                .Where(j => j.PostingDate.Date == date.Date)
                .Select(j => new JournalLine
                {
                    PostingDate = j.PostingDate,
                    Debit = j.Debit,
                    Credit = j.Credit,
                    AccountID = j.AccountID,
                    AccountCode = j.Account.AccountCode,
                    AccountName = j.Account.Name,
                    VoucherNo = j.JournalEntry.Voucher.VoucherNo,
                    SourceModule = j.JournalEntry.Voucher.SourceModule,
                    Narration = j.Narration
                })
                .OrderBy(j => j.PostingDate)
                .ToListAsync();
        }

        public async Task<List<Account>> TrialBalanceAsync(DateTime from, DateTime to)
        {
            return await _db.JournalLines
                .Where(j => j.PostingDate >= from && j.PostingDate <= to)
                .GroupBy(j => new
                {
                    j.AccountID,
                    j.Account.AccountCode,
                    j.Account.Name,
                    j.Account.NormalBalance
                })
                .Select(g => new Account
                {
                    AccountID = g.Key.AccountID,
                    AccountCode = g.Key.AccountCode,
                    Name = g.Key.Name,
                    TotalDebit = g.Sum(x => x.Debit),
                    TotalCredit = g.Sum(x => x.Credit),
                    Balance = g.Key.NormalBalance == 'D'
                        ? g.Sum(x => x.Debit) - g.Sum(x => x.Credit)
                        : g.Sum(x => x.Credit) - g.Sum(x => x.Debit)
                })
                .OrderBy(a => a.AccountCode)
                .ToListAsync();
        }

        public async Task<List<JournalLine>> LedgerAsync(int accountId, DateTime from, DateTime to)
        {
            return await _db.JournalLines
                .Where(j =>
                    j.AccountID == accountId &&
                    j.PostingDate >= from.Date &&
                    j.PostingDate <= to.Date)
                .OrderBy(j => j.PostingDate)
                .ThenBy(j => j.JournalLineID)
                .Select(j => new JournalLine
                {
                    JournalLineID = j.JournalLineID,
                    JournalID = j.JournalID,
                    AccountID = j.AccountID,
                    AccountCode = j.Account.AccountCode,
                    AccountName = j.Account.Name,
                    PostingDate = j.PostingDate,
                    Debit = j.Debit,
                    Credit = j.Credit,
                    Narration = j.Narration,
                    VoucherNo = j.JournalEntry.Voucher.VoucherNo,
                    SourceModule = j.JournalEntry.Voucher.SourceModule
                })
                .ToListAsync();
        }

        public async Task<List<Account>> GetActiveAccountsAsync()
        {
            return await _db.Accounts
                .Where(a => a.IsActive)
                .OrderBy(a => a.AccountCode)
                .Select(a => new Account
                {
                    AccountID = a.AccountID,
                    AccountCode = a.AccountCode,
                    Name = a.Name
                })
                .ToListAsync();
        }
    }
}