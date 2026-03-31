using BillingERP.Application.DTOs;

namespace BillingERP.Application.Interfaces
{
    public interface IExpenseService
    {
        Task<IEnumerable<ExpenseDto>> GetAllAsync();
        Task<ExpenseDto?> GetByIdAsync(long id);
        Task<ExpenseDto> CreateAsync(ExpenseDto expenseDto);
        Task<ExpenseDto?> UpdateAsync(long id, ExpenseDto expenseDto);
        Task<bool> DeleteAsync(long id); // ✅ FIXED
    }
}
