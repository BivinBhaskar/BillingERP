using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.MVC.Controllers
{
    [Authorize]
    public class CustomerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            try
            {
                var customers = await client.GetFromJsonAsync<IEnumerable<CustomerDto>>("api/customer");
                var sortedCustomer = customers?
                    .OrderBy(p => p.CustomerId)
                    .ToList() ?? new List<CustomerDto>();
                return View(sortedCustomer);
            }
            catch
            {
                ViewBag.ErrorMessage = "Unable to load Customers at the moment. Please try again later.";
                return View(new List<CustomerDto>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            try
            {
                var customer = await client.GetFromJsonAsync<CustomerDto>($"api/customer/{id}");
                if (customer == null)
                    return NotFound();

                return View(customer);
            }
            catch
            {
                return View("Error", new { Message = "Unable to load Customer details." });
            }
        }

        [HttpGet]
        public IActionResult Create() => View(new CustomerDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var response = await client.PostAsJsonAsync("api/customer", model);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Failed to create Customer. {errorMessage}");
            }
            catch
            {
                ModelState.AddModelError("", "Unable to connect to API. Please try again later.");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var customer = await client.GetFromJsonAsync<CustomerDto>($"api/customer/{id}");
            if (customer == null)
                return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PutAsJsonAsync($"api/customer/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update Customer.");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var customer = await client.GetFromJsonAsync<CustomerDto>($"api/customer/{id}");
            if (customer == null)
                return NotFound();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromForm] int CustomerId)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.DeleteAsync($"api/customer/{CustomerId}");

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to delete customer");
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        // ✅ AJAX: Create Customer from Order Page
        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] CustomerDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.CustomerName))
                return BadRequest("Customer name is required.");

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("api/customer", dto);

            if (!response.IsSuccessStatusCode)
                return BadRequest("Failed to add customer.");

            var createdCustomer = await response.Content.ReadFromJsonAsync<CustomerDto>();

            return Ok(new
            {
                customerId = createdCustomer?.CustomerId,
                customerName = createdCustomer?.CustomerName
            });
        }
    }
}
