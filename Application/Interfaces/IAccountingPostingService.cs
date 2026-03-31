using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.Interfaces
{
    public interface IAccountingPostingService
    {
        Task PostExpenseAsync(long expenseId, string postedBy);
        Task PostPaymentAsync(long paymentId, string postedBy);
    }
}
