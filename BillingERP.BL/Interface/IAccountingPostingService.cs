using BillingERP.Lib.Dtos;

namespace BillingERP.BL.Services
{
    public interface IAccountingPostingService
    {
        Task PostExpenseAsync(long expenseId, string postedBy);
        Task PostPaymentAsync(long paymentId, string postedBy);
    }

}
