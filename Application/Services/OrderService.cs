using AutoMapper;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Application.DTOs;

namespace BillingERP.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(data);
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);
            return order == null ? null : _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> CreateAsync(OrderDto dto)
        {
            var entity = _mapper.Map<Order>(dto);
            var created = await _repository.CreateAsync(entity);
            return _mapper.Map<OrderDto>(created);
        }

        public async Task<IEnumerable<OrderDto>> GetTodaysOrdersAsync()
        {
            var data = await _repository.GetTodaysOrdersAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(data);
        }

        public Task<bool> DeleteAsync(int id)
            => _repository.DeleteAsync(id);

        //public Task<Invoice> GenerateInvoiceAsync(int orderId)
        //    => _repository.GenerateInvoiceAsync(orderId);

        //public Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId)
        //    => _repository.GetInvoiceByOrderIdAsync(orderId);

        public Task<decimal> GetTodaysSalesAsync()
            => _repository.GetTodaysSalesAsync();


        //public Task<Invoice> CreateQuickInvoiceAsync(
        //    int customerId,
        //    string? paymentMode,
        //    string? remarks,
        //    List<OrderItem> items)
        //    => _repository.CreateQuickInvoiceAsync(customerId, paymentMode, remarks, items);
        public async Task<InvoiceDto> GenerateInvoiceAsync(int orderId)
        {
            var invoice = await _repository.GenerateInvoiceAsync(orderId);
            return _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<InvoiceDto?> GetInvoiceByOrderIdAsync(int orderId)
        {
            var invoice = await _repository.GetInvoiceByOrderIdAsync(orderId);
            return invoice == null ? null : _mapper.Map<InvoiceDto>(invoice);
        }

        public async Task<InvoiceDto> CreateQuickInvoiceAsync(
            int customerId,
            string? paymentMode,
            string? remarks,
            List<OrderItemDto> items)
        {
            var entityItems = _mapper.Map<List<OrderItem>>(items);

            var invoice = await _repository.CreateQuickInvoiceAsync(
                customerId,
                paymentMode,
                remarks,
                entityItems
            );

            return _mapper.Map<InvoiceDto>(invoice);
        }
        public Task TriggerDashboardUpdateAsync()
            => _repository.TriggerDashboardUpdateAsync();
    }
}