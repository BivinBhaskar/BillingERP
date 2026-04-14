using BillingERP.Application.DTOs;

namespace BillingERP.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
        Task<OrderDto> CreateAsync(OrderDto order);
        Task<bool> DeleteAsync(int id);

        Task<InvoiceDto> GenerateInvoiceAsync(int orderId);
        Task<InvoiceDto?> GetInvoiceByOrderIdAsync(int orderId);

        Task<decimal> GetTodaysSalesAsync();
        Task<IEnumerable<OrderDto>> GetTodaysOrdersAsync();

        Task<InvoiceDto> CreateQuickInvoiceAsync(
            int customerId,
            string? paymentMode,
            string? remarks,
            List<OrderItemDto> items
        );

        Task TriggerDashboardUpdateAsync();
    }
}