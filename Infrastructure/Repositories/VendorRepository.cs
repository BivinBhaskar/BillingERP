using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class VendorRepository : IVendorRepository
    {
        private readonly BillingContext _context;

        public VendorRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Vendor>> GetAllAsync()
        {
            return await _context.Vendor
                .OrderByDescending(v => v.CreatedDate)
                .ToListAsync();
        }

        public async Task<Vendor?> GetByIdAsync(long id)
        {
            return await _context.Vendor
                .FirstOrDefaultAsync(v => v.VendorID == id);
        }

        public async Task<Vendor> CreateAsync(Vendor vendor)
        {
            _context.Vendor.Add(vendor);
            await _context.SaveChangesAsync();
            return vendor;
        }

        public async Task<Vendor?> UpdateAsync(Vendor vendor)
        {
            var existing = await _context.Vendor.FindAsync(vendor.VendorID);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(vendor);
            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var vendor = await _context.Vendor.FindAsync(id);
            if (vendor == null) return false;

            _context.Vendor.Remove(vendor);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}