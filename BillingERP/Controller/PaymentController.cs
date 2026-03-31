using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.MVC.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public PaymentController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // ✅ GET: Payment/Index
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            var payments = await client.GetFromJsonAsync<IEnumerable<PaymentDto>>("api/payments");
            var sortedPayments = payments?.OrderByDescending(p => p.PaymentDate).ToList() ?? new List<PaymentDto>();
            var dailyIncome = await client.GetFromJsonAsync<IEnumerable<DailyIncomeDto>>("api/payments/dailyincome?days=7");
            ViewBag.DailyIncome = dailyIncome?.Select(x => new
            {
                Date = x.Date.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                TotalAmount = x.TotalAmount
            }).ToList();

            return View(sortedPayments);
        }



        // ✅ GET: Payment/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            try
            {
                var payment = await client.GetFromJsonAsync<PaymentDto>($"api/payments/{id}");
                if (payment == null)
                    return NotFound();

                return View(payment);
            }
            catch
            {
                return View("Error", new { Message = "Unable to load payment details." });
            }
        }

        // ✅ GET: Payment/Create
        [HttpGet]
        public IActionResult Create() => View(new PaymentDto());

        // ✅ POST: Payment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            try
            {
                var response = await client.PostAsJsonAsync("api/payments", model);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Failed to create payment. {errorMessage}");
            }
            catch
            {
                ModelState.AddModelError("", "Unable to connect to API. Please try again later.");
            }

            return View(model);
        }

        // ✅ GET: Payment/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var payment = await client.GetFromJsonAsync<PaymentDto>($"api/payments/{id}");
            if (payment == null)
                return NotFound();
            return View(payment);
        }

        // ✅ POST: Payment/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PaymentDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PutAsJsonAsync($"api/payments/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update payment.");
            return View(model);
        }

        // ✅ GET: Payment/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var payment = await client.GetFromJsonAsync<PaymentDto>($"api/payments/{id}");
            if (payment == null)
                return NotFound();

            return View(payment);
        }

        // ✅ POST: Payment/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromForm] int PaymentID)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.DeleteAsync($"api/payments/{PaymentID}");

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to delete payment.");
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        // ✅ AJAX: Create Payment (for inline use, like Order Page or Quick Add)
        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] PaymentDto dto)
        {
            if (dto.Amount <= 0)
                return BadRequest("Payment amount must be greater than zero.");

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("api/payments", dto);

            if (!response.IsSuccessStatusCode)
                return BadRequest("Failed to add payment.");

            var createdPayment = await response.Content.ReadFromJsonAsync<PaymentDto>();

            return Ok(new
            {
                paymentID = createdPayment?.PaymentID,
                amount = createdPayment?.Amount,
                mode = createdPayment?.PaymentMode
            });
        }
    }
}
