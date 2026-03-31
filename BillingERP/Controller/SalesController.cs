using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using BillingERP.Domain.Entities;

namespace BillingERP.Controllers
{
    public class SalesController : Controller
    {
        private readonly IHttpClientFactory _http;
        public SalesController(IHttpClientFactory http) => _http = http;

        private HttpClient Api() => _http.CreateClient("ApiClient");

        public async Task<IActionResult> Index()
        {
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() } // 🔥 FIX
            };

            var orders = await Api().GetFromJsonAsync<IEnumerable<OrderDto>>(
                "api/orders",
                jsonOptions
            );

            // Filter orders where IsOnline is false
            var offlineOrders = orders?.Where(o => o.IsOnline == false).ToList();

            return View(offlineOrders);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new OrderDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderDto dto, string ItemsJson)
        {
            dto.Items = !string.IsNullOrEmpty(ItemsJson)
                ? JsonSerializer.Deserialize<List<OrderItemDto>>(
                    ItemsJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter() } // 🔥 FIX
                    }) ?? new()
                : new();

            if (!dto.Items.Any())
            {
                ModelState.AddModelError("", "Add at least one product.");
                await LoadDropdowns();
                return View(dto);
            }

            dto.TotalAmount = dto.Items.Sum(i => i.Total);
            dto.OrderNo ??= $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}";
            dto.IsOnline = false;

            var response = await Api().PostAsJsonAsync("api/orders", dto);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to create order.");
            await LoadDropdowns();
            return View(dto);
        }

        private async Task LoadDropdowns()
        {
            var api = Api();

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
            };

            ViewBag.Customers = await api.GetFromJsonAsync<IEnumerable<CustomerDto>>(
                "api/customer",
                jsonOptions
            );

            ViewBag.Products = await api.GetFromJsonAsync<IEnumerable<ProductDto>>(
                "api/product",
                jsonOptions
            );
        }

    }
}
