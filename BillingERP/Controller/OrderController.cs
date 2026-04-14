using BillingERP.Application.DTOs;
using BillingERP.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BillingERP.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IHttpClientFactory _http;
        public OrderController(IHttpClientFactory http) => _http = http;

        private HttpClient Api() => _http.CreateClient("ApiClient");

        // =========================
        // INDEX
        // =========================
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

            var orders = await response.Content.ReadFromJsonAsync<IEnumerable<OrderDto>>(jsonOptions)
                         ?? new List<OrderDto>();

            var onlineOrders = orders?.Where(o => o.IsOnline == true).ToList();
            return View(onlineOrders);
        }



        //public async Task<IActionResult> Index()
        //{
        //    var orders = await Api().GetFromJsonAsync<IEnumerable<OrderDto>>(
        //        "api/orders",
        //        new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true, // 🔥 IMPORTANT
        //            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        //        }
        //    );

        //    return View(orders);
        //}



        // =========================
        // CREATE (GET)
        // =========================
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View(new OrderDto());
        }

        // =========================
        // CREATE (POST)
        // =========================
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(OrderDto dto, string ItemsJson)
        //{
        //    dto.Items = !string.IsNullOrEmpty(ItemsJson)
        //        ? JsonSerializer.Deserialize<List<OrderItemDto>>(
        //            ItemsJson,
        //            new JsonSerializerOptions
        //            {
        //                PropertyNameCaseInsensitive = true,
        //                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        //            }) ?? new()
        //        : new();

        //    if (dto == null || !dto.Items.Any())
        //    {
        //        ModelState.AddModelError("", "Order must have at least one item.");
        //        await LoadDropdowns();
        //        return View(dto);
        //    }

        //    foreach (var item in dto.Items)
        //    {
        //        if (!Enum.IsDefined(typeof(ProductSize), item.Size))
        //        {
        //            ModelState.AddModelError("", $"Invalid size for ProductID {item.ProductID}");
        //            await LoadDropdowns();
        //            return View(dto);
        //        }
        //    }

        //    dto.TotalAmount = dto.Items.Sum(i => i.Total);
        //    dto.OrderNo ??= $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}";
        //    dto.IsOnline = true;

        //    var response = await Api().PostAsJsonAsync("api/orders", dto);

        //    if (response.IsSuccessStatusCode)
        //        return RedirectToAction(nameof(Index));

        //    ModelState.AddModelError("", "Failed to create order.");
        //    await LoadDropdowns();
        //    return View(dto);
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderDto dto, string ItemsJson)
        {
            dto.Items = !string.IsNullOrEmpty(ItemsJson)
                ? JsonSerializer.Deserialize<List<OrderItemDto>>(ItemsJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new()
                : new();

            if (dto == null || !dto.Items.Any())
            {
                ModelState.AddModelError("", "Order must have at least one item.");
                await LoadDropdowns();
                return View(dto);
            }

            var response = await Api().PostAsJsonAsync("api/orders", dto);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to create order.");
            await LoadDropdowns();
            return View(dto);
        }



        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var order = await Api().GetFromJsonAsync<OrderDto>(
                $"api/orders/{id}",
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true, // 🔥 IMPORTANT
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                });

            return View(order);
        }


        // =========================
        // DELETE
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int orderId)
        {
            await Api().DeleteAsync($"api/orders/{orderId}");
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // GENERATE INVOICE
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateInvoice(int orderId)
        {
            var response = await Api().PostAsync($"api/orders/{orderId}/invoice", null);
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Invoice", new { id = orderId });

            TempData["Error"] = "Invoice generation failed.";
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // INVOICE VIEW
        // =========================
        [HttpGet]
        public async Task<IActionResult> Invoice(int id)
        {
            var response = await Api().GetAsync($"api/orders/{id}/invoice");

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Invoice not found.";
                return RedirectToAction(nameof(Index));
            }

            var invoice = await response.Content.ReadFromJsonAsync<InvoiceDto>(
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                });

            return View(invoice);
        }


        // =========================
        // DROPDOWNS
        // =========================
        private async Task LoadDropdowns()
        {
            var api = Api();

            ViewBag.Customers = await api.GetFromJsonAsync<IEnumerable<CustomerDto>>("api/customer");

            ViewBag.Products = await api.GetFromJsonAsync<IEnumerable<ProductDto>>(
                "api/product",
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                }
            );

            ViewBag.Sizes = Enum.GetValues(typeof(ProductSize))
                .Cast<ProductSize>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString().StartsWith("_")
                            ? e.ToString().Substring(1)
                            : e.ToString()
                })
                .ToList();
        }

    }
}
