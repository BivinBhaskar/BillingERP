using BillingERP.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.Interfaces
{
    public interface IAccountingReportService
    {
        Task<List<JournalLineDto>> DayBookAsync(DateTime date);
        Task<List<AccountDto>> TrialBalanceAsync(DateTime from, DateTime to);
        Task<List<JournalLineDto>> LedgerAsync(int accountId, DateTime from, DateTime to);
        Task<List<AccountDto>> GetActiveAccountsAsync();
    }
}
