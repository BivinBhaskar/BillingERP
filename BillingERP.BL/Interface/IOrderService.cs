using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;

namespace BillingERP.BL.Services
{
    public interface IOrderService
    {
        // 🔹 Basic CRUD Operations
        Task<IEnumerable<OrderDto>> GetAllAsync();
        Task<OrderDto?> GetByIdAsync(int id);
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
            List<OrderItem> items
        );
        Task TriggerDashboardUpdateAsync();
    }
}
