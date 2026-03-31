using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Enums;
using BillingERP.Lib.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class OrderService : IOrderService
    {
        private readonly BillingContext _ctx;
        private readonly IMapper _mapper;

        public OrderService(BillingContext context, IMapper mapper)
        {
            _ctx = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _ctx.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetByIdAsync(int id)
        {
            var order = await _ctx.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            return order == null ? null : _mapper.Map<OrderDto>(order);
        }

        // 🔥 CREATE ORDER (Variant-based stock)
        public async Task<Order> CreateAsync(Order order)
        {
            var strategy = _ctx.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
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
                        _ctx.ProductVariants.Update(variant);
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
            });
        }

        // 🔥 DELETE ORDER (Restore variant stock)
        public async Task<bool> DeleteAsync(int id)
        {
            var order = await _ctx.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
                return false;

            foreach (var item in order.Items)
            {
                var variant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
                    v.ProductID == item.ProductID &&
                    v.Size == item.Size);

                if (variant != null)
                {
                    variant.Quantity += item.Quantity;
                    _ctx.ProductVariants.Update(variant);
                }
            }

            if (order.Items.Any())
                _ctx.OrderItems.RemoveRange(order.Items);

            _ctx.Orders.Remove(order);
            await _ctx.SaveChangesAsync();

            return true;
        }

        // 🔹 Generate Invoice
        public async Task<Invoice> GenerateInvoiceAsync(int orderId)
        {
            var order = await _ctx.Orders
                .Include(o => o.Items)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderID == orderId);

            if (order == null)
                throw new Exception("Order not found.");
            if (order.IsConverted)
                throw new Exception("Order already invoiced.");

            var grandTotal = order.Items.Sum(i => (i.UnitPrice * i.Quantity) - i.Discount + i.Tax);

            var invoice = new Invoice
            {
                InvoiceNo = $"INV-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                OrderID = order.OrderID,
                PaymentMode = order.PaymentMode,
                Remarks = order.Remarks,
                InvoiceDate = DateTime.UtcNow,
                GrandTotal = grandTotal
            };

            _ctx.Invoices.Add(invoice);

            order.TotalAmount = grandTotal;
            order.IsConverted = true;
            order.Status = "Invoiced";

            await _ctx.SaveChangesAsync();

            var payment = new Payment
            {
                InvoiceID = invoice.InvoiceID,
                CustomerID = order.CustomerID,
                Amount = grandTotal,
                PaymentMode = order.PaymentMode ?? "Pending",
                IsCustomerPayment = true,
                CreatedBy = "System",
                CreatedAt = DateTime.UtcNow,
                Notes = $"Auto-created payment record for invoice {invoice.InvoiceNo}"
            };

            if (payment.PaymentMode?.ToLower() == "credit")
                payment.Amount = 0;

            _ctx.Payment.Add(payment);
            await _ctx.SaveChangesAsync();

            return invoice;
        }

        public async Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId) =>
            await _ctx.Invoices
                .Include(i => i.Order)
                    .ThenInclude(o => o.Customer)
                .Include(i => i.Order)
                    .ThenInclude(o => o.Items)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(i => i.OrderID == orderId);

        public async Task<decimal> GetTodaysSalesAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _ctx.Invoices
                .Where(i => i.InvoiceDate >= today && i.InvoiceDate < today.AddDays(1))
                .SumAsync(i => (decimal?)i.GrandTotal) ?? 0;
        }

        public async Task<IEnumerable<Order>> GetTodaysOrdersAsync()
        {
            var today = DateTime.UtcNow.Date;
            return await _ctx.Orders
                .Include(o => o.Customer)
                .Where(o => o.OrderDate >= today && o.OrderDate < today.AddDays(1))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        // 🔥 Quick Invoice (Variant-based)
        public async Task<Invoice> CreateQuickInvoiceAsync(int customerId, string? paymentMode, string? remarks, List<OrderItem> items)
        {
            if (items == null || !items.Any())
                throw new Exception("At least one item is required.");

            var order = new Order
            {
                CustomerID = customerId,
                PaymentMode = paymentMode ?? "Cash",
                Remarks = remarks,
                OrderDate = DateTime.UtcNow,
                Items = items,
                Status = "Invoiced"
            };

            using var transaction = await _ctx.Database.BeginTransactionAsync();
            try
            {
                _ctx.Orders.Add(order);
                await _ctx.SaveChangesAsync();

                foreach (var item in items)
                {
                    var variant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
                        v.ProductID == item.ProductID &&
                        v.Size == item.Size);

                    if (variant == null)
                        throw new Exception($"Variant not found for ProductID {item.ProductID}, Size {item.Size}");

                    if (variant.Quantity < item.Quantity)
                        throw new Exception($"Insufficient stock for size {item.Size}. Available: {variant.Quantity}");

                    variant.Quantity -= item.Quantity;
                    _ctx.ProductVariants.Update(variant);
                }

                await _ctx.SaveChangesAsync();

                var invoice = await GenerateInvoiceAsync(order.OrderID);
                await transaction.CommitAsync();

                return invoice;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // 🔹 Dashboard
        public async Task TriggerDashboardUpdateAsync()
        {
            var todaySales = await GetTodaysSalesAsync();
            var lowStockItems = await _ctx.Product
                .Include(p => p.Variants)
                .Where(p => p.Variants.Sum(v => v.Quantity) <= (p.ReorderLevel ?? 5))
                .Select(p => new
                {
                    p.ProductID,
                    p.Name,
                    TotalStock = p.Variants.Sum(v => v.Quantity)
                })
                .ToListAsync();

            Console.WriteLine($"[Dashboard Update] Today's Sales: ₹{todaySales}, Low Stock Items: {lowStockItems.Count}");
        }
    }
}
