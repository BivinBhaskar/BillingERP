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

        public async Task<Order> CreateAsync(Order order)
        {
            using var transaction = await _ctx.Database.BeginTransactionAsync();

            try
            {
                order.OrderNo ??= $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}";
                order.OrderDate = DateTime.UtcNow;
                order.Status ??= "Invoiced";

                _ctx.Orders.Add(order);
                await _ctx.SaveChangesAsync();

                foreach (var item in order.Items)
                {
                    var variant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
                        v.ProductID == item.ProductID &&
                        v.Size == item.Size);

                    if (variant == null)
                        throw new Exception("Variant not found");

                    if (variant.Quantity < item.Quantity)
                        throw new Exception("Insufficient stock");

                    variant.Quantity -= item.Quantity;
                }

                await _ctx.SaveChangesAsync();
                await transaction.CommitAsync();

                return order;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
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
                .Include(o => o.Items)
                .Include(o => o.Customer)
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