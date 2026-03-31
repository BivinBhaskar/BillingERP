using BillingERP.Domain.Entities;

namespace BillingERP.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task<IEnumerable<Payment>> GetAllAsync();
        Task<Payment?> GetByIdAsync(int id);
        Task<Payment> CreateAsync(Payment payment);
        Task<Payment?> UpdateAsync(Payment payment);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<(DateTime Date, decimal Total)>>
            GetDailyIncomeAsync(DateTime start, DateTime end);
    }
}