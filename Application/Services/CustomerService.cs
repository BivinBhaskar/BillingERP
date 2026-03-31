using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;

namespace BillingERP.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllAsync()
        {
            var customers = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CustomerDto>>(customers);
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);
            return customer == null ? null : _mapper.Map<CustomerDto>(customer);
        }

        public async Task<CustomerDto> CreateAsync(CustomerDto dto)
        {
            var entity = _mapper.Map<Customer>(dto);
            var created = await _repository.CreateAsync(entity);
            return _mapper.Map<CustomerDto>(created);
        }

        public async Task<CustomerDto?> UpdateAsync(int id, CustomerDto dto)
        {
            var entity = _mapper.Map<Customer>(dto);
            entity.CustomerId = id;

            var updated = await _repository.UpdateAsync(entity);
            return updated == null ? null : _mapper.Map<CustomerDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}