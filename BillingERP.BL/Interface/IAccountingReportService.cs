using BillingERP.Lib.Dtos;

namespace BillingERP.BL.Services
{
    public interface IAccountingReportService
    {
        Task<List<JournalLineDto>> DayBookAsync(DateTime date);
        Task<List<AccountDto>> TrialBalanceAsync(DateTime from, DateTime to);
        Task<List<JournalLineDto>> LedgerAsync(int accountId, DateTime from, DateTime to);
        Task<List<AccountDto>> GetActiveAccountsAsync();
    }

}