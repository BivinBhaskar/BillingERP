using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;

namespace BillingERP.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IAccountingPostingService _postingService;
        private readonly IMapper _mapper;

        public PaymentService(
            IPaymentRepository repository,
            IAccountingPostingService postingService,
            IMapper mapper)
        {
            _repository = repository;
            _postingService = postingService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(data);
        }

        public async Task<PaymentDto?> GetByIDAsync(int id)
        {
            var payment = await _repository.GetByIdAsync(id);
            return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto> CreateAsync(PaymentDto dto)
        {
            var payment = _mapper.Map<Payment>(dto);

            payment.CreatedAt = DateTime.UtcNow;
            payment.IsPostedToAccounts = false;

            var created = await _repository.CreateAsync(payment);

            await _postingService.PostPaymentAsync(created.PaymentID, "SYSTEM");

            return _mapper.Map<PaymentDto>(created);
        }

        public async Task<PaymentDto?> UpdateAsync(int id, PaymentDto dto)
        {
            var entity = _mapper.Map<Payment>(dto);
            entity.PaymentID = id;

            var updated = await _repository.UpdateAsync(entity);

            return updated == null ? null : _mapper.Map<PaymentDto>(updated);
        }

        public Task<bool> DeleteAsync(int id)
            => _repository.DeleteAsync(id);

        public async Task<IEnumerable<DailyIncomeDto>> GetDailyIncomeAsync(int days = 7)
        {
            var start = DateTime.UtcNow.Date.AddDays(-days + 1);
            var end = DateTime.UtcNow.Date.AddDays(1);

            var data = await _repository.GetDailyIncomeAsync(start, end);

            var result = Enumerable.Range(0, days)
                .Select(i => start.AddDays(i))
                .Select(d => new DailyIncomeDto
                {
                    Date = d,
                    TotalAmount = data
                        .FirstOrDefault(x => x.Date == d).Total
                });

            return result;
        }
    }
}