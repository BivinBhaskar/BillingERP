using BillingERP.Domain.Entities;

namespace BillingERP.Domain.Interfaces
{
    public interface IExpenseRepository
    {
        Task<IEnumerable<Expense>> GetAllAsync();
        Task<Expense?> GetByIdAsync(long id);
        Task<Expense> CreateAsync(Expense expense);
        Task<Expense?> UpdateAsync(Expense expense);
        Task<bool> DeleteAsync(long id);

        Task<Stock> SaveStockAsync(Stock stock, string productName,
            decimal purchasePrice, decimal retailPrice, int size);

        Task UpdateProductStatusAsync(long productId);
    }
}