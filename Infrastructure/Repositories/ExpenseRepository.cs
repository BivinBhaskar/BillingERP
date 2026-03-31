using BillingERP.Domain.Entities;
using BillingERP.Domain.Enums;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly BillingContext _context;

        public ExpenseRepository(BillingContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Expense>> GetAllAsync()
        {
            return await _context.Expense
                .Include(e => e.Vendor)
                .Include(e => e.Items)
                .OrderByDescending(e => e.ExpenseID)
                .ToListAsync();
        }

        public async Task<Expense?> GetByIdAsync(long id)
        {
            return await _context.Expense
                .Include(e => e.Vendor)
                .Include(e => e.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(e => e.ExpenseID == id);
        }

        public async Task<Expense> CreateAsync(Expense expense)
        {
            _context.Expense.Add(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<Expense?> UpdateAsync(Expense expense)
        {
            _context.Expense.Update(expense);
            await _context.SaveChangesAsync();
            return expense;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var exp = await _context.Expense
                .Include(e => e.Items)
                .FirstOrDefaultAsync(e => e.ExpenseID == id);

            if (exp == null) return false;

            _context.Stock.RemoveRange(exp.Items);
            _context.Expense.Remove(exp);

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Stock> SaveStockAsync(
            Stock stock,
            string productName,
            decimal purchasePrice,
            decimal retailPrice,
            int size)
        {
            var product = await _context.Product
                .FirstOrDefaultAsync(p => p.Name.ToLower() == productName.ToLower());

            if (product == null)
            {
                product = new Product
                {
                    Name = productName,
                    Description = productName,
                    Price = retailPrice,
                    PurchasePrice = purchasePrice,
                    CreatedDate = DateTime.UtcNow,
                    Status = Status.Active
                };

                _context.Product.Add(product);
                await _context.SaveChangesAsync();
            }

            var variant = await _context.ProductVariants
                .FirstOrDefaultAsync(v =>
                    v.ProductID == product.ProductID &&
                    v.Size == (ProductSize)size);

            if (variant == null)
            {
                variant = new ProductVariant
                {
                    ProductID = product.ProductID,
                    Size = (ProductSize)size,
                    Quantity = (int)stock.Quantity
                };
                _context.ProductVariants.Add(variant);
            }
            else
            {
                variant.Quantity += (int)stock.Quantity;
            }

            await _context.SaveChangesAsync();

            stock.ProductID = product.ProductID;

            _context.Stock.Add(stock);
            await _context.SaveChangesAsync();

            return stock;
        }

        public async Task UpdateProductStatusAsync(long productId)
        {
            var product = await _context.Product.FindAsync(productId);

            var totalStock = await _context.ProductVariants
                .Where(v => v.ProductID == productId)
                .SumAsync(v => v.Quantity);

            product.Status = totalStock <= (product.ReorderLevel ?? 5)
                ? Status.LowStock
                : Status.Active;

            await _context.SaveChangesAsync();
        }
    }
}