//using AutoMapper;
//using BillingERP.DL.Data;
//using BillingERP.Lib.Dtos;
//using BillingERP.Lib.Models;
//using Microsoft.EntityFrameworkCore;

//namespace BillingERP.BL.Services
//{
//    public class ExpenseService : IExpenseService
//    {
//        private readonly BillingContext _context;
//        private readonly IMapper _mapper;

//        public ExpenseService(BillingContext context, IMapper mapper)
//        {
//            _context = context;
//            _mapper = mapper;
//        }

//        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
//        {
//            var expenses = await _context.Expense
//                .Include(e => e.Vendor)
//                .OrderByDescending(e => e.ExpenseID)
//                .ToListAsync();

//            return _mapper.Map<IEnumerable<ExpenseDto>>(expenses);
//        }

//        public async Task<ExpenseDto?> GetByIdAsync(long id)
//        {
//            var expense = await _context.Expense
//                .Include(e => e.Vendor)
//                .FirstOrDefaultAsync(p => p.ExpenseID == id);

//            return expense == null ? null : _mapper.Map<ExpenseDto>(expense);
//        }

//        public async Task<ExpenseDto> CreateAsync(ExpenseDto expenseDto)
//        {
//            var expense = _mapper.Map<Expense>(expenseDto);

//            _context.Expense.Add(expense);
//            await _context.SaveChangesAsync();

//            var createdExpense = await _context.Expense
//                .Include(e => e.Vendor)
//                .FirstOrDefaultAsync(e => e.ExpenseID == expense.ExpenseID);

//            return _mapper.Map<ExpenseDto>(createdExpense);
//        }


//        public async Task<ExpenseDto?> UpdateAsync(long id, ExpenseDto expenseDto)
//        {
//            var expense = await _context.Expense.FindAsync(id);

//            if (expense == null) return null;

//            _mapper.Map(expenseDto, expense);
//            await _context.SaveChangesAsync();

//            var updatedExpense = await _context.Expense
//             .Include(e => e.Vendor)
//             .FirstOrDefaultAsync(e => e.ExpenseID == id);

//            return _mapper.Map<ExpenseDto>(expense);
//        }

//        public async Task<bool> DeleteAsync(long expenseId)
//        {
//            var expense = await _context.Expense.FindAsync(expenseId);
//            if (expense == null) return false;

//            _context.Expense.Remove(expense);
//            await _context.SaveChangesAsync();
//            return true;
//        }
//    }
//}



//using AutoMapper;
//using BillingERP.DL.Data;
//using BillingERP.Lib.Dtos;
//using BillingERP.Lib.Models;
//using Microsoft.EntityFrameworkCore;

//namespace BillingERP.BL.Services
//{
//    public class ExpenseService : IExpenseService
//    {
//        private readonly BillingContext _context;
//        private readonly IMapper _mapper;

//        public ExpenseService(BillingContext context, IMapper mapper)
//        {
//            _context = context;
//            _mapper = mapper;
//        }

//        // =========================
//        // GET ALL
//        // =========================
//        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
//        {
//            var data = await _context.Expense
//                .Include(e => e.Vendor)
//                .Include(e => e.Items)
//                .OrderByDescending(e => e.ExpenseID)
//                .ToListAsync();

//            return _mapper.Map<IEnumerable<ExpenseDto>>(data);
//        }

//        // =========================
//        // GET ONE
//        // =========================
//        public async Task<ExpenseDto?> GetByIdAsync(long id)
//        {
//            var expense = await _context.Expense
//                .Include(e => e.Vendor)
//                .Include(e => e.Items)
//                    .ThenInclude(i => i.Product)
//                .FirstOrDefaultAsync(e => e.ExpenseID == id);

//            if (expense == null)
//                return null;

//            var dto = _mapper.Map<ExpenseDto>(expense);

//            if (dto.Items != null)
//            {
//                foreach (var it in dto.Items)
//                {
//                    var db = expense.Items.First(x => x.StockID == it.StockID);
//                    it.PurchasePrice = db.Product?.PurchasePrice ?? 0;
//                    it.RetailPrice = db.Product?.Price ?? 0;
//                }
//            }

//            return dto;
//        }

//        // =========================
//        // CREATE
//        // =========================
//        public async Task<ExpenseDto> CreateAsync(ExpenseDto dto)
//        {
//            using var tx = await _context.Database.BeginTransactionAsync();

//            var expense = _mapper.Map<Expense>(dto);
//            expense.Items = new List<Stock>();
//            expense.IsPostedToAccounts = false; // 🔒 important

//            _context.Expense.Add(expense);
//            await _context.SaveChangesAsync();

//            if (dto.Items != null)
//            {
//                foreach (var it in dto.Items)
//                    await SaveStock(it, expense.ExpenseID);
//            }

//            expense.Amount = dto.Amount;

//            await _context.SaveChangesAsync();
//            await tx.CommitAsync();

//            return _mapper.Map<ExpenseDto>(expense);
//        }

//        // =========================
//        // UPDATE
//        // =========================
//        public async Task<ExpenseDto?> UpdateAsync(long id, ExpenseDto dto)
//        {
//            using var tx = await _context.Database.BeginTransactionAsync();

//            var expense = await _context.Expense
//                .Include(e => e.Items)
//                .FirstOrDefaultAsync(e => e.ExpenseID == id);

//            if (expense == null)
//                return null;

//            // 🔒 ACCOUNTING LOCK
//            if (expense.IsPostedToAccounts)
//                throw new Exception("Posted expense cannot be modified.");

//            var existing = expense.Items.ToList();
//            var incoming = dto.Items ?? new List<StockDto>();

//            foreach (var dbItem in existing)
//            {
//                var dtoItem = incoming.FirstOrDefault(x => x.StockID == dbItem.StockID);
//                if (dtoItem != null)
//                {
//                    dbItem.ProductName = dtoItem.ProductName;
//                    dbItem.Quantity = dtoItem.Quantity;
//                    dbItem.UnitPrice = dtoItem.RetailPrice;
//                    dbItem.Tax = dtoItem.Tax;
//                    dbItem.Discount = dtoItem.Discount;
//                    dbItem.Total = (dtoItem.RetailPrice * dtoItem.Quantity)
//                                   + dtoItem.Tax
//                                   - dtoItem.Discount;

//                    var product = await _context.Product
//                        .FirstOrDefaultAsync(p => p.ProductID == dbItem.ProductID);

//                    if (product != null)
//                    {
//                        product.Name = dtoItem.ProductName;
//                        product.Price = dtoItem.RetailPrice;
//                        product.PurchasePrice = dtoItem.PurchasePrice;
//                    }
//                }
//            }

//            foreach (var item in incoming.Where(x => x.StockID == 0))
//                await SaveStock(item, expense.ExpenseID);

//            var removed = existing
//                .Where(db => !incoming.Any(i => i.StockID == db.StockID))
//                .ToList();

//            if (removed.Any())
//                _context.Stock.RemoveRange(removed);

//            _mapper.Map(dto, expense);
//            expense.Amount = dto.Amount;

//            await _context.SaveChangesAsync();
//            await tx.CommitAsync();

//            return _mapper.Map<ExpenseDto>(expense);
//        }

//        // =========================
//        // DELETE
//        // =========================
//        public async Task<bool> DeleteAsync(long id)
//        {
//            var exp = await _context.Expense
//                .Include(e => e.Items)
//                .FirstOrDefaultAsync(e => e.ExpenseID == id);

//            if (exp == null)
//                return false;

//            // 🔒 ACCOUNTING LOCK
//            if (exp.IsPostedToAccounts)
//                throw new Exception("Posted expense cannot be deleted.");

//            _context.Stock.RemoveRange(exp.Items);
//            _context.Expense.Remove(exp);

//            await _context.SaveChangesAsync();
//            return true;
//        }

//        // =========================
//        // SAVE STOCK
//        // =========================
//        private async Task<Stock> SaveStock(StockDto dto, long expenseId)
//        {
//            var product = await _context.Product
//                .FirstOrDefaultAsync(p => p.Name.ToLower() == dto.ProductName.ToLower());

//            if (product == null)
//            {
//                product = new Product
//                {
//                    Name = dto.ProductName,
//                    Description = dto.ProductName,
//                    Quantity = (int)dto.Quantity,
//                    Price = dto.RetailPrice,
//                    PurchasePrice = dto.PurchasePrice,
//                    CreatedDate = DateTime.UtcNow
//                };

//                _context.Product.Add(product);
//                await _context.SaveChangesAsync();
//            }
//            else
//            {
//                product.Quantity += (int)dto.Quantity;
//                product.Price = dto.RetailPrice;
//                product.PurchasePrice = dto.PurchasePrice;
//                await _context.SaveChangesAsync();
//            }

//            decimal total = (dto.RetailPrice * dto.Quantity)
//                            + dto.Tax
//                            - dto.Discount;

//            var item = new Stock
//            {
//                ExpenseID = expenseId,
//                ProductID = product.ProductID,
//                ProductName = dto.ProductName,
//                Quantity = dto.Quantity,
//                UnitPrice = dto.RetailPrice,
//                Tax = dto.Tax,
//                Discount = dto.Discount,
//                Total = total
//            };

//            _context.Stock.Add(item);
//            await _context.SaveChangesAsync();

//            return item;
//        }
//    }
//}



using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Enums;
using BillingERP.Lib.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class ExpenseService : IExpenseService
    {
        private readonly BillingContext _context;
        private readonly IMapper _mapper;

        public ExpenseService(BillingContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET ALL EXPENSES
        public async Task<IEnumerable<ExpenseDto>> GetAllAsync()
        {
            var data = await _context.Expense
                .Include(e => e.Vendor)
                .Include(e => e.Items)
                .OrderByDescending(e => e.ExpenseID)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ExpenseDto>>(data);
        }

        // GET ONE EXPENSE
        public async Task<ExpenseDto?> GetByIdAsync(long id)
        {
            var expense = await _context.Expense
                .Include(e => e.Vendor)
                .Include(e => e.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(e => e.ExpenseID == id);

            if (expense == null)
                return null;
            var dto = _mapper.Map<ExpenseDto>(expense);

            foreach (var it in dto.Items)
            {
                var db = expense.Items.First(x => x.StockID == it.StockID);

                it.PurchasePrice = db.Product?.PurchasePrice ?? 0;
                it.RetailPrice = db.Product?.Price ?? 0;
            }

            return dto;
        }


        // CREATE EXPENSE
        public async Task<ExpenseDto> CreateAsync(ExpenseDto dto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    var expense = _mapper.Map<Expense>(dto);
                    expense.Items = new List<Stock>();

                    _context.Expense.Add(expense);
                    await _context.SaveChangesAsync();

                    // Save all items
                    if (dto.Items != null)
                    {
                        foreach (var it in dto.Items)
                        {
                            await SaveStock(it, expense.ExpenseID);
                        }
                    }

                    // Save user-entered amount
                    expense.Amount = dto.Amount;

                    _context.Expense.Update(expense);
                    await _context.SaveChangesAsync();

                    await tx.CommitAsync();

                    return _mapper.Map<ExpenseDto>(expense);
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            });
        }


        public async Task<ExpenseDto?> UpdateAsync(long id, ExpenseDto dto)
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _context.Database.BeginTransactionAsync();
                try
                {
                    var expense = await _context.Expense
                        .Include(e => e.Items)
                        .FirstOrDefaultAsync(e => e.ExpenseID == id);

                    if (expense == null)
                        return null;

                    // 🔒 ACCOUNTING LOCK
                    if (expense.IsPostedToAccounts)
                        throw new Exception("Posted expense cannot be modified.");

                    var existing = expense.Items.ToList();
                    var incoming = dto.Items ?? new List<StockDto>();

                    foreach (var dbItem in existing)
                    {
                        var dtoItem = incoming.FirstOrDefault(x => x.StockID == dbItem.StockID);
                        if (dtoItem != null)
                        {
                            dbItem.ProductName = dtoItem.ProductName;
                            dbItem.Quantity = dtoItem.Quantity;
                            dbItem.UnitPrice = dtoItem.RetailPrice;
                            dbItem.Tax = dtoItem.Tax;
                            dbItem.Discount = dtoItem.Discount;
                            dbItem.Total = (dtoItem.RetailPrice * dtoItem.Quantity)
                                           + dtoItem.Tax
                                           - dtoItem.Discount;

                            var product = await _context.Product
                                .FirstOrDefaultAsync(p => p.ProductID == dbItem.ProductID);

                            if (product != null)
                            {
                                product.Name = dtoItem.ProductName;
                                product.Price = dtoItem.RetailPrice;
                                product.PurchasePrice = dtoItem.PurchasePrice;
                            }
                        }
                    }

                    foreach (var item in incoming.Where(x => x.StockID == 0))
                        await SaveStock(item, expense.ExpenseID);

                    var removed = existing
                        .Where(db => !incoming.Any(i => i.StockID == db.StockID))
                        .ToList();

                    if (removed.Any())
                        _context.Stock.RemoveRange(removed);

                    _mapper.Map(dto, expense);
                    expense.Amount = dto.Amount;

                    await _context.SaveChangesAsync();
                    await tx.CommitAsync();

                    return _mapper.Map<ExpenseDto>(expense);
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            });
        }





        // DELETE EXPENSE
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

        // SAVE ONE ITEM + UPDATE PRODUCT STOCK
        private async Task<Stock> SaveStock(StockDto dto, long expenseId)
        {
            var product = await _context.Product
                .FirstOrDefaultAsync(p => p.Name.ToLower() == dto.ProductName.ToLower());

            if (product == null)
            {
                product = new Product
                {
                    Name = dto.ProductName,
                    Description = dto.ProductName,
                    Price = dto.RetailPrice,
                    PurchasePrice = dto.PurchasePrice,
                    CreatedDate = DateTime.UtcNow,
                    Status = Status.Active
                };

                _context.Product.Add(product);
                await _context.SaveChangesAsync();
            }

            // 🔥 Update ProductVariant (real stock)
            var variant = await _context.ProductVariants.FirstOrDefaultAsync(v =>
                v.ProductID == product.ProductID &&
                v.Size == dto.Size);

            if (variant == null)
            {
                variant = new ProductVariant
                {
                    ProductID = product.ProductID,
                    Size = dto.Size,
                    Quantity = (int)dto.Quantity
                };
                _context.ProductVariants.Add(variant);
            }
            else
            {
                variant.Quantity += (int)dto.Quantity;
                _context.ProductVariants.Update(variant);
            }

            await _context.SaveChangesAsync();

            // 🔥 Update Product Status
            var totalStock = await _context.ProductVariants
                .Where(v => v.ProductID == product.ProductID)
                .SumAsync(v => v.Quantity);

            product.Status = totalStock <= (product.ReorderLevel ?? 5)
                ? Status.LowStock
                : Status.Active;

            _context.Product.Update(product);
            await _context.SaveChangesAsync();

            // 🔥 Log stock history
            decimal total = (dto.RetailPrice * dto.Quantity) + dto.Tax - dto.Discount;

            var item = new Stock
            {
                ExpenseID = expenseId,
                ProductID = product.ProductID,
                ProductName = dto.ProductName,
                Size = dto.Size,
                Quantity = dto.Quantity,
                UnitPrice = dto.RetailPrice,
                Tax = dto.Tax,
                Discount = dto.Discount,
                Total = total
            };

            _context.Stock.Add(item);
            await _context.SaveChangesAsync();

            return item;
        }


    }
}
