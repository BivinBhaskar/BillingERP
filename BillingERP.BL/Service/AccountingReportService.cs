using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class AccountingReportService : IAccountingReportService
    {
        private readonly BillingContext _db;

        public AccountingReportService(BillingContext db)
        {
            _db = db;
        }

        // =========================
        // DAY BOOK
        // =========================
        public async Task<List<JournalLineDto>> DayBookAsync(DateTime date)
        {
            return await _db.JournalLines
                .Where(j => j.PostingDate.Date == date.Date)
                .Select(j => new JournalLineDto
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

        // =========================
        // TRIAL BALANCE
        // =========================
        public async Task<List<AccountDto>> TrialBalanceAsync(DateTime from, DateTime to)
        {
            var query = await _db.JournalLines
                .Where(j => j.PostingDate >= from && j.PostingDate <= to)
                .GroupBy(j => new
                {
                    j.AccountID,
                    j.Account.AccountCode,
                    j.Account.Name,
                    j.Account.NormalBalance
                })
                .Select(g => new AccountDto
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

            return query;
        }

        // =========================
        // LEDGER
        // =========================
        //public async Task<List<JournalLineDto>> LedgerAsync(int accountId, DateTime from, DateTime to)
        //{
        //    return await _db.JournalLines
        //        .Where(j =>
        //            j.AccountID == accountId &&
        //            j.PostingDate >= from &&
        //            j.PostingDate <= to)
        //        .Select(j => new JournalLineDto
        //        {
        //            PostingDate = j.PostingDate,
        //            Debit = j.Debit,
        //            Credit = j.Credit,
        //            Narration = j.Narration,
        //            VoucherNo = j.JournalEntry.Voucher.VoucherNo,
        //            SourceModule = j.JournalEntry.Voucher.SourceModule
        //        })
        //        .OrderBy(j => j.PostingDate)
        //        .ToListAsync();
        //}

        public async Task<List<JournalLineDto>> LedgerAsync(int accountId, DateTime from, DateTime to)
        {
            return await _db.JournalLines
                .Where(j =>
                    j.AccountID == accountId &&
                    j.PostingDate >= from.Date &&
                    j.PostingDate <= to.Date)
                .OrderBy(j => j.PostingDate)
                .ThenBy(j => j.JournalLineID)
                .Select(j => new JournalLineDto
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
        public async Task<List<AccountDto>> GetActiveAccountsAsync()
        {
            return await _db.Accounts
                .Where(a => a.IsActive)
                .OrderBy(a => a.AccountCode)
                .Select(a => new AccountDto
                {
                    AccountID = a.AccountID,
                    AccountCode = a.AccountCode,
                    Name = a.Name
                })
                .ToListAsync();
        }
    }
}