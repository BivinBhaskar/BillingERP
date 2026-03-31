//using BillingERP.Application.DTOs;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BillingERP.Application.Interfaces
//{
//    public interface IReportService
//    {
//        Task<(bool Success, string? Message)> PostExpenseAsync(ExpenseDto dto);
//        Task<(bool Success, string? Message)> PostInvoiceAsync(InvoiceDto dto);
//        Task<(bool Success, string? Message)> PostPaymentAsync(PaymentDto dto);

//        Task<List<AccountDto>> TrialBalanceAsync(DateTime? asOf = null);
//        Task<List<JournalLineDto>> DayBookAsync(DateTime from, DateTime to);
//        Task<List<JournalLineDto>> LedgerAsync(
//            int accountId,
//            DateTime? from = null,
//            DateTime? to = null
//        );
//    }
//}
