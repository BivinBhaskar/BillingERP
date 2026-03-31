using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;

namespace BillingERP.Application.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly IExpenseRepository _repository;
        private readonly IMapper _mapper;

        public ExpenseService(
            IExpenseRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ExpenseDto>>(data);
        }

        public async Task<ExpenseDto?> GetByIdAsync(long id)
        {
            var expense = await _repository.GetByIdAsync(id);
            return expense == null ? null : _mapper.Map<ExpenseDto>(expense);
        }

        public async Task<ExpenseDto> CreateAsync(ExpenseDto dto)
        {
            var expense = _mapper.Map<Expense>(dto);
            expense.Items = new List<Stock>();

            var created = await _repository.CreateAsync(expense);

            return _mapper.Map<ExpenseDto>(created);
        }

        public async Task<ExpenseDto?> UpdateAsync(long id, ExpenseDto dto)
        {
            var expense = _mapper.Map<Expense>(dto);
            expense.ExpenseID = id;

            var updated = await _repository.UpdateAsync(expense);

            return updated == null
                ? null
                : _mapper.Map<ExpenseDto>(updated);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}