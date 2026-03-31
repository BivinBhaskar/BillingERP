using BillingERP.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllAsync();
        Task<PaymentDto?> GetByIDAsync(int id);
        Task<PaymentDto> CreateAsync(PaymentDto dto);
        Task<PaymentDto?> UpdateAsync(int id, PaymentDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<DailyIncomeDto>> GetDailyIncomeAsync(int days = 7);

    }
}
