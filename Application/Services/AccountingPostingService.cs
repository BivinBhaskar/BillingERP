using AutoMapper;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Interfaces;
using BillingERP.Domain.Entities;


namespace BillingERP.Application.Services
{
    public class AccountingPostingService : IAccountingPostingService
    {
        private readonly IAccountingPostingRepository _repository;

        public AccountingPostingService(IAccountingPostingRepository repository)
        {
            _repository = repository;
        }

        public Task PostExpenseAsync(long expenseId, string postedBy)
            => _repository.PostExpenseAsync(expenseId, postedBy);

        public Task PostPaymentAsync(long paymentId, string postedBy)
            => _repository.PostPaymentAsync(paymentId, postedBy);
    }
}