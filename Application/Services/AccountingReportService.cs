using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Interfaces;

namespace BillingERP.Application.Services
{
    public class AccountingReportService : IAccountingReportService
    {
        private readonly IAccountingReportRepository _repository;
        private readonly IMapper _mapper;

        public AccountingReportService(
            IAccountingReportRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<JournalLineDto>> DayBookAsync(DateTime date)
        {
            var data = await _repository.DayBookAsync(date);
            return _mapper.Map<List<JournalLineDto>>(data);
        }

        public async Task<List<AccountDto>> TrialBalanceAsync(DateTime from, DateTime to)
        {
            var data = await _repository.TrialBalanceAsync(from, to);
            return _mapper.Map<List<AccountDto>>(data);
        }

        public async Task<List<JournalLineDto>> LedgerAsync(int accountId, DateTime from, DateTime to)
        {
            var data = await _repository.LedgerAsync(accountId, from, to);
            return _mapper.Map<List<JournalLineDto>>(data);
        }

        public async Task<List<AccountDto>> GetActiveAccountsAsync()
        {
            var data = await _repository.GetActiveAccountsAsync();
            return _mapper.Map<List<AccountDto>>(data);
        }
    }
}