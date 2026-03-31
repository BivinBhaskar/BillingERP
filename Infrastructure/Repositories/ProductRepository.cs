using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly BillingContext _context;

        public ProductRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Product
                .Include(p => p.Variants)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Product
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            _context.Product.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product?> UpdateAsync(Product product)
        {
            var existing = await _context.Product
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == product.ProductID);

            if (existing == null)
                return null;

            _context.Entry(existing).CurrentValues.SetValues(product);

            _context.ProductVariants.RemoveRange(existing.Variants);
            existing.Variants = product.Variants;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Product
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (existing == null)
                return false;

            _context.Product.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold)
        {
            return await _context.Product
                .Include(p => p.Variants)
                .Where(p => p.Variants.Sum(v => v.Quantity) <= (p.ReorderLevel ?? threshold))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
        {
            return await _context.Product
                .Include(p => p.Variants)
                .Where(p => p.Name.Contains(searchTerm))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}