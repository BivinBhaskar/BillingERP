using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using BillingERP.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace BillingERP.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _http;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(IHttpClientFactory http, ILogger<DashboardController> logger)
        {
            _http = http;
            _logger = logger;
        }

        private HttpClient Api() => _http.CreateClient("ApiClient");

        public async Task<IActionResult> Index()
        {
            try
            {
                // ✅ 1️⃣ Dashboard Summary
                var summaryResponse = await Api().GetAsync("api/dashboard/summary");
                if (!summaryResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Dashboard summary failed: {Status}", summaryResponse.StatusCode);
                    ViewBag.Summary = new { todaySales = 0, todaysOrdersCount = 0, pendingOrders = 0, invoicedOrders = 0 };
                }
                else
                {
                    var summaryJson = await summaryResponse.Content.ReadAsStringAsync();
                    ViewBag.Summary = JsonSerializer.Deserialize<dynamic>(summaryJson);
                }

                // ✅ 2️⃣ Low-stock products
                var lowStockResponse = await Api().GetAsync("api/dashboard/lowstock");
                if (!lowStockResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Low stock API failed: {Status}", lowStockResponse.StatusCode);
                    ViewBag.LowStock = new List<ProductDto>();
                }
                else
                {
                    var lowStockJson = await lowStockResponse.Content.ReadAsStringAsync();

                    // 🔥 Fix enum problems
                    lowStockJson = lowStockJson.Replace("\"category\":0", "\"category\":\"Unknown\"");
                    lowStockJson = lowStockJson.Replace("\"category\":null", "\"category\":\"Unknown\"");

                    ViewBag.LowStock = JsonSerializer.Deserialize<IEnumerable<ProductDto>>(
                        lowStockJson,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                        });
                }

                // ✅ 3️⃣ Top-selling products
                var topProductsResponse = await Api().GetAsync("api/dashboard/top-products");
                if (!topProductsResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Top products API failed: {Status}", topProductsResponse.StatusCode);
                    ViewBag.TopProducts = new List<dynamic>();
                }
                else
                {
                    var json = await topProductsResponse.Content.ReadAsStringAsync();
                    ViewBag.TopProducts = JsonSerializer.Deserialize<IEnumerable<dynamic>>(json);
                }

                // ✅ 4️⃣ Monthly sales chart
                var chartResponse = await Api().GetAsync("api/dashboard/sales-chart");
                if (!chartResponse.IsSuccessStatusCode)
                {
                    var status = chartResponse.StatusCode;
                    var body = await chartResponse.Content.ReadAsStringAsync();
                    _logger.LogWarning("Sales chart API failed: {Status} - {Body}", status, body);
                    ViewBag.ChartData = new List<dynamic>();
                }
                else
                {
                    var json = await chartResponse.Content.ReadAsStringAsync();
                    ViewBag.ChartData = JsonSerializer.Deserialize<IEnumerable<dynamic>>(json);
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Dashboard failed to load.");
                ViewBag.Error = $"Dashboard failed to load: {ex.Message}";
                return View();
            }
        }
    }
}
