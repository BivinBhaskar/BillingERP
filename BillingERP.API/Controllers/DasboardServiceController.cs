using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly IExpenseService _expenseService;

        public DashboardController(
            IOrderService orderService,
            IProductService productService,
            IExpenseService expenseService)
        {
            _orderService = orderService;
            _productService = productService;
            _expenseService = expenseService;
        }

        // ✅ MAIN DASHBOARD SUMMARY
        [HttpGet("summary")]
        public async Task<IActionResult> GetDashboardSummary()
        {
            var today = DateTime.UtcNow.Date;

            var orders = await _orderService.GetAllAsync();
            var expenses = await _expenseService.GetAllAsync();

            // 🔹 Today's Orders
            var todaysOrders = orders
                .Where(o => o.OrderDate >= today && o.OrderDate < today.AddDays(1))
                .Select(o => new
                {
                    o.OrderID,
                    o.OrderDate,
                    o.TotalAmount,
                    CustomerName = o.Customer.CustomerName ?? "—"
                })
                .ToList();

            // 🔹 Today's Sales
            var todaysSales = todaysOrders.Sum(o => o.TotalAmount);

            // 🔹 Order Counts
            var totalOrders = orders.Count();
            var pendingOrders = orders.Count(o => o.Status == "Pending");
            var invoicedOrders = orders.Count(o => o.Status == "Invoiced");

            // 🔹 Low Stock (variant-based)
            var lowStock = await _productService.GetLowStockProductsAsync();

            // 🔹 Expenses
            var todayExpenses = expenses
                .Where(e => e.Date.Date == today)
                .Sum(e => e.Amount);

            var totalExpenses = expenses.Sum(e => e.Amount);

            // 🔹 Top 5 Customers
            var topCustomers = orders
                .Where(o => !string.IsNullOrEmpty(o.Customer.CustomerName))
                .GroupBy(o => o.Customer.CustomerName)
                .Select(g => new
                {
                    Name = g.Key,
                    TotalSpent = g.Sum(x => x.TotalAmount)
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(5)
                .ToList();

            // 🔹 Top 5 Products (SIZE-WISE)
            var topProducts = orders
                .SelectMany(o => o.Items)
                .GroupBy(i => new { i.ProductName, i.Size })
                .Select(g => new
                {
                    ProductName = g.Key.ProductName,
                    Size = g.Key.Size,
                    QuantitySold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToList();

            // 🔹 Monthly Sales
            var monthlySales = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Total = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            return Ok(new
            {
                todaysSales,
                todaysOrders,
                todayExpenses,
                totalOrders,
                pendingOrders,
                invoicedOrders,
                lowStock,
                topCustomers,
                topProducts,
                monthlySales
            });
        }

        // ✅ LOW STOCK API
        [HttpGet("lowstock")]
        public async Task<IActionResult> GetLowStock()
        {
            var lowStock = await _productService.GetLowStockProductsAsync();
            return Ok(lowStock);
        }

        // ✅ TOP PRODUCTS (SIZE-WISE)
        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts()
        {
            var orders = await _orderService.GetAllAsync();

            var topProducts = orders
                .SelectMany(o => o.Items)
                .GroupBy(i => new { i.ProductName, i.Size })
                .Select(g => new
                {
                    ProductName = g.Key.ProductName,
                    Size = g.Key.Size,
                    QuantitySold = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Total)
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(5)
                .ToList();

            return Ok(topProducts);
        }

        // ✅ MONTHLY SALES CHART
        [HttpGet("sales-chart")]
        public async Task<IActionResult> GetMonthlySalesChart()
        {
            var orders = await _orderService.GetAllAsync();

            var monthly = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Sales = g.Sum(o => o.TotalAmount)
                })
                .OrderBy(x => x.Month)
                .ToList();

            return Ok(monthly);
        }
    }
}
