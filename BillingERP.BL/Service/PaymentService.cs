using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;
using BillingERP.BL.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{

    public class PaymentService : IPaymentService
    {
        private readonly BillingContext _context;
        private readonly IMapper _mapper;
        private readonly IAccountingPostingService _postingService;


        public PaymentService(BillingContext context, IMapper mapper, IAccountingPostingService postingService)
        {
            _context = context;
            _mapper = mapper;
            _postingService = postingService;
        }
        public async Task<IEnumerable<PaymentDto>> GetAllAsync()
        {
            var payments = await _context.Payment
                .Include(p => p.Customer)
                .Include(p => p.Supplier)
                .Include(p => p.Invoice)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<PaymentDto?> GetByIDAsync(int id)
        {
            var payment = await _context.Payment
                .Include(p => p.Customer)
                .Include(p => p.Supplier)
                .Include(p => p.Invoice)
                .FirstOrDefaultAsync(p => p.PaymentID == id);

            return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto> CreateAsync(PaymentDto dto)
        {
            using var tx = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1️⃣ Save Payment First
                var payment = _mapper.Map<Payment>(dto);

                payment.CreatedAt = DateTime.UtcNow;
                payment.IsPostedToAccounts = false;

                _context.Payment.Add(payment);
                await _context.SaveChangesAsync();


                // 2️⃣ AUTO POST INTO ACCOUNTING
                await _postingService.PostPaymentAsync(
                    payment.PaymentID,
                    "SYSTEM"
                );


                // 3️⃣ Reload Updated Payment
                var updated = await _context.Payment
                    .FirstAsync(p => p.PaymentID == payment.PaymentID);

                await tx.CommitAsync();

                return _mapper.Map<PaymentDto>(updated);
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }


        public async Task<PaymentDto?> UpdateAsync(int id, PaymentDto dto)
        {
            var existing = await _context.Payment.FindAsync(id);
            if (existing == null) return null;

            _mapper.Map(dto, existing);
            await _context.SaveChangesAsync();

            return _mapper.Map<PaymentDto>(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Payment.FirstOrDefaultAsync(p => p.PaymentID == id);
            if (existing == null) return false;

            _context.Payment.Remove(existing);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<IEnumerable<DailyIncomeDto>> GetDailyIncomeAsync(int days = 7)
        {
            var startDate = DateTime.UtcNow.Date.AddDays(-days + 1);
            var today = DateTime.UtcNow.Date;

            // Fetch relevant payments first
            var payments = await _context.Payment
                .Where(p => p.PaymentDate >= startDate && p.PaymentDate <= today.AddDays(1))
                .AsNoTracking()
                .ToListAsync();

            // Group in-memory by date only (ignore time)
            var dailyData = payments
                .GroupBy(p => p.PaymentDate.Date)
                .Select(g => new DailyIncomeDto
                {
                    Date = g.Key,
                    TotalAmount = g.Sum(x => x.Amount)
                })
                .OrderBy(x => x.Date)
                .ToList();

            // Fill any missing days (0 income)
            var allDays = Enumerable.Range(0, days)
                .Select(i => startDate.AddDays(i))
                .Select(d => new DailyIncomeDto
                {
                    Date = d,
                    TotalAmount = dailyData.FirstOrDefault(x => x.Date == d)?.TotalAmount ?? 0
                })
                .ToList();

            return allDays;
        }



    }
}
