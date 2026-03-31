using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly BillingContext _context;

        public PaymentRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetAllAsync()
        {
            return await _context.Payment
                .Include(p => p.Customer)
                .Include(p => p.Supplier)
                .Include(p => p.Invoice)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payment
                .Include(p => p.Customer)
                .Include(p => p.Supplier)
                .Include(p => p.Invoice)
                .FirstOrDefaultAsync(p => p.PaymentID == id);
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            _context.Payment.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> UpdateAsync(Payment payment)
        {
            _context.Payment.Update(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Payment.FindAsync(id);
            if (existing == null) return false;

            _context.Payment.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<(DateTime Date, decimal Total)>>
            GetDailyIncomeAsync(DateTime start, DateTime end)
        {
            return await _context.Payment
                .Where(p => p.PaymentDate >= start && p.PaymentDate <= end)
                .GroupBy(p => p.PaymentDate.Date)
                .Select(g => new ValueTuple<DateTime, decimal>(
                    g.Key,
                    g.Sum(x => x.Amount)))
                .ToListAsync();
        }
    }
}