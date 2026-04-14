using BillingERP.Domain.Entities;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly BillingContext _ctx;

        public OrderRepository(BillingContext context)
        {
            _ctx = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _ctx.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _ctx.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderID == id);
        }

        //public async Task<Order> CreateAsync(Order order)
        //{
        //    using var transaction = await _ctx.Database.BeginTransactionAsync();

        //    try
        //    {
        //        order.OrderNo ??= $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}";
        //        if (order.OrderDate == default) order.OrderDate = DateTime.UtcNow;
        //        order.Status ??= "Invoiced";

        //        _ctx.Orders.Add(order);
        //        await _ctx.SaveChangesAsync();

        //        foreach (var item in order.Items)
        //        {
        //            var variant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
        //                v.ProductID == item.ProductID &&
        //                v.Size == item.Size);

        //            if (variant == null)
        //                throw new Exception("Variant not found");

        //            if (variant.Quantity < item.Quantity)
        //                throw new Exception("Insufficient stock");

        //            variant.Quantity -= item.Quantity;
        //        }

        //        await _ctx.SaveChangesAsync();
        //        await transaction.CommitAsync();

        //        return order;
        //    }
        //    catch
        //    {
        //        await transaction.RollbackAsync();
        //        throw;
        //    }
        //}


        public async Task<Order> CreateAsync(Order order)
        {
            var strategy = _ctx.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _ctx.Database.BeginTransactionAsync();

                try
                {
                    foreach (var item in order.Items)
                    {
                        item.Order = order;
                    }

                    order.OrderNo ??= $"ORD-{DateTime.UtcNow:yyyyMMddHHmmssfff}";
                    if (order.OrderDate == default) order.OrderDate = DateTime.UtcNow;
                    order.Status ??= "Invoiced";

                    _ctx.Orders.Add(order);
                    await _ctx.SaveChangesAsync();
                    var productIds = order.Items.Select(i => i.ProductID).ToList();

                    var variants = await _ctx.ProductVariants
                        .Where(v => productIds.Contains(v.ProductID))
                        .ToListAsync();

                    foreach (var item in order.Items)
                    {
                        var variant = variants.FirstOrDefault(v =>
                            v.ProductID == item.ProductID &&
                            v.Size == item.Size);

                        Console.WriteLine($"DEBUG: ProductID={item.ProductID}, Size={(int)item.Size}");

                        if (variant == null)
                            throw new Exception("Variant not found");

                        if (variant.Quantity < item.Quantity)
                            throw new Exception("Insufficient stock");

                        variant.Quantity -= item.Quantity;
                    }

                    //foreach (var item in order.Items)
                    //{
                    //    Console.WriteLine($"DEBUG => ProductID: {item.ProductID}, Size: {item.Size}");
                    //}

                    await _ctx.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return order;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _ctx.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null) return false;

            foreach (var item in order.Items)
            {
                var variant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
                    v.ProductID == item.ProductID &&
                    v.Size == item.Size);

                if (variant != null)
                    variant.Quantity += item.Quantity;
            }

            _ctx.OrderItems.RemoveRange(order.Items);
            _ctx.Orders.Remove(order);

            await _ctx.SaveChangesAsync();
            return true;
        }

        // ---- Invoice ----

        public async Task<Invoice> GenerateInvoiceAsync(int orderId)
        {
            var order = await _ctx.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstAsync(o => o.OrderID == orderId);

            var grandTotal = order.Items.Sum(i =>
                (i.UnitPrice * i.Quantity) - i.Discount + i.Tax);

            var invoice = new Invoice
            {
                InvoiceNo = $"INV-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                OrderID = orderId,
                PaymentMode = order.PaymentMode,
                InvoiceDate = DateTime.UtcNow,
                GrandTotal = grandTotal
            };

            _ctx.Invoices.Add(invoice);

            order.TotalAmount = grandTotal;
            order.IsConverted = true;
            order.Status = "Invoiced";

            await _ctx.SaveChangesAsync();

            return invoice;
        }

        public async Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId)
        {
            return await _ctx.Invoices
                .Include(i => i.Order)
                    .ThenInclude(o => o.Customer)
                .Include(i => i.Order)
                    .ThenInclude(o => o.Items)
                        .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(i => i.OrderID == orderId);
        }

        public async Task<decimal> GetTodaysSalesAsync()
        {
            var today = DateTime.UtcNow.Date;

            return await _ctx.Invoices
                .Where(i => i.InvoiceDate >= today &&
                            i.InvoiceDate < today.AddDays(1))
                .SumAsync(i => (decimal?)i.GrandTotal) ?? 0;
        }

        public async Task<IEnumerable<Order>> GetTodaysOrdersAsync()
        {
            var today = DateTime.UtcNow.Date;

            return await _ctx.Orders
                .Include(o => o.Customer)
                .Where(o => o.OrderDate >= today &&
                            o.OrderDate < today.AddDays(1))
                .ToListAsync();
        }

        public async Task TriggerDashboardUpdateAsync()
        {
            var todaySales = await GetTodaysSalesAsync();

            Console.WriteLine($"Dashboard update {todaySales}");
        }

        public async Task<Invoice> CreateQuickInvoiceAsync(
            int customerId,
            string? paymentMode,
            string? remarks,
            List<OrderItem> items)
        {
            var order = new Order
            {
                CustomerID = customerId,
                PaymentMode = paymentMode,
                Remarks = remarks,
                Items = items
            };

            await CreateAsync(order);

            return await GenerateInvoiceAsync(order.OrderID);
        }
    }
}