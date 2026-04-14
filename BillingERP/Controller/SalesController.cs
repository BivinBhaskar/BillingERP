using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Enums;

namespace BillingERP.Controllers
{
    public class SalesController : Controller
    {
        private readonly IHttpClientFactory _http;
        public SalesController(IHttpClientFactory http) => _http = http;

        private HttpClient Api() => _http.CreateClient("ApiClient");

        public async Task<IActionResult> Index()
        {
            var response = await Api().GetAsync("api/orders");

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                throw new Exception("API ERROR: " + err);
            }

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var orders = await response.Content
                .ReadFromJsonAsync<IEnumerable<OrderDto>>(jsonOptions)
                ?? new List<OrderDto>();

            var offlineOrders = orders.Where(o => o.IsOnline == false).ToList();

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
                ? JsonSerializer.Deserialize<List<OrderItemDto>>(ItemsJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter() }
                    }) ?? new()
                : new();

            // 🔥 ensure size + decimal
            foreach (var item in dto.Items)
            {
                if (item.Size == null)
                    item.Size = ProductSize.Unknown;

                item.Quantity = Convert.ToDecimal(item.Quantity);
            }

            if (dto.CustomerID <= 0)
            {
                ModelState.AddModelError("", "Customer is required.");
                await LoadDropdowns();
                return View(dto);
            }

            if (!dto.Items.Any())
            {
                ModelState.AddModelError("", "Order must have at least one item.");
                await LoadDropdowns();
                return View(dto);
            }

            var response = await Api().PostAsJsonAsync("api/orders", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", error);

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
