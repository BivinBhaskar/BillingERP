using BillingERP.Domain.Entities;


namespace BillingERP.Domain.Interfaces
{
    public interface IAccountingPostingRepository
    {
        Task PostExpenseAsync(long expenseId, string postedBy);
        Task PostPaymentAsync(long paymentId, string postedBy);
    }
}