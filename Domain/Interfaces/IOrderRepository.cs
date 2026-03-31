using BillingERP.Domain.Entities;

namespace BillingERP.Domain.Interfaces
{
    public interface IOrderRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<Order> CreateAsync(Order order);
        Task<bool> DeleteAsync(int id);

        Task<Invoice> GenerateInvoiceAsync(int orderId);
        Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId);

        Task<decimal> GetTodaysSalesAsync();
        Task<IEnumerable<Order>> GetTodaysOrdersAsync();

        Task<Invoice> CreateQuickInvoiceAsync(
            int customerId,
            string? paymentMode,
            string? remarks,
            List<OrderItem> items);

        Task TriggerDashboardUpdateAsync();
    }
}