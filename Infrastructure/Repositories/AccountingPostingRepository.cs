using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class AccountingPostingRepository : IAccountingPostingRepository
    {
        private readonly BillingContext _db;

        public AccountingPostingRepository(BillingContext db)
        {
            _db = db;
        }

        public async Task PostExpenseAsync(long expenseId, string postedBy)
        {
            throw new NotImplementedException();
        }

        public async Task PostPaymentAsync(long paymentId, string postedBy)
        {
            throw new NotImplementedException();
        }
    }
}