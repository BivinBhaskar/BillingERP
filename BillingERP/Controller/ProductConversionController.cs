using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BillingERP.MVC.Controllers
{
    [Authorize]
    public class ProductConversionController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductConversionController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: ProductConversion/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var json = await client.GetStringAsync("api/product");

                var products = JsonSerializer.Deserialize<IEnumerable<ProductDto>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter() }
                    }
                );

                ViewBag.Products = products ?? new List<ProductDto>();
            }
            catch
            {
                ViewBag.Products = new List<ProductDto>();
                ViewBag.ErrorMessage = "Unable to load products.";
            }

            return View(new ProductConversionDto());
        }

        // POST: ProductConversion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductConversionDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadProducts();
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var response = await client.PostAsJsonAsync("api/ProductConversion", model);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Product Converted Successfully!";
                    return RedirectToAction(nameof(Create));
                }

                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Conversion failed. {error}");
            }
            catch
            {
                ModelState.AddModelError("", "Unable to connect to API. Please try again later.");
            }

            await LoadProducts();
            return View(model);
        }

        // Helper method to load products for dropdown reuse
        private async Task LoadProducts()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var json = await client.GetStringAsync("api/product");

                var products = JsonSerializer.Deserialize<IEnumerable<ProductDto>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new JsonStringEnumConverter() }
                    }
                );

                ViewBag.Products = products ?? new List<ProductDto>();
            }
            catch
            {
                ViewBag.Products = new List<ProductDto>();
            }
        }

        // ============================
        // AJAX Conversion API (OPTIONAL)
        // ============================
        [HttpPost]
        public async Task<IActionResult> ConvertAjax([FromBody] ProductConversionDto dto)
        {
            if (dto.FromProductID == 0 || dto.ToProductID == 0)
                return BadRequest("Product selection required.");

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("api/ProductConversion", dto);

            if (!response.IsSuccessStatusCode)
                return BadRequest("Conversion failed.");

            return Ok("Converted successfully.");
        }
    }
}
