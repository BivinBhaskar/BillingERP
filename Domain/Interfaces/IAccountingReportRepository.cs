using BillingERP.Domain.Entities;


namespace BillingERP.Domain.Interfaces
{
    public interface IAccountingReportRepository
    {
        Task<List<JournalLine>> DayBookAsync(DateTime date);
        Task<List<Account>> TrialBalanceAsync(DateTime from, DateTime to);
        Task<List<JournalLine>> LedgerAsync(int accountId, DateTime from, DateTime to);
        Task<List<Account>> GetActiveAccountsAsync();
    }
}