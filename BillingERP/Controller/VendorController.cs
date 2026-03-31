using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.MVC.Controllers
{
    [Authorize]
    public class VendorController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public VendorController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            try
            {
                var vendors = await client.GetFromJsonAsync<IEnumerable<VendorDto>>("api/vendor");
                var sortedVendors = vendors?
                    .OrderBy(p => p.VendorID)
                    .ToList() ?? new List<VendorDto>();
                return View(sortedVendors);
            }
            catch (HttpRequestException)
            {
                //_logger.LogError(ex, "Failed to load products for tenant {TenantId}", User?.FindFirst("tenant_id")?.Value);
                ViewBag.ErrorMessage = "Unable to load Vendors at the moment. Please try again later.";
                return View(new List<VendorDto>());
            }
        }

        [HttpGet]
        public IActionResult Create() => View(new VendorDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VendorDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            try
            {
                var response = await client.PostAsJsonAsync("api/vendor", model);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                var errorMessage = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"Failed to create Vendor. {errorMessage}");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Unable to connect to API. Please try again later.");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var vendor = await client.GetFromJsonAsync<VendorDto>($"api/vendor/{id}");
            if (vendor == null)
                return NotFound();
            return View(vendor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, VendorDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PutAsJsonAsync($"api/vendor/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update Vendor.");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var vendor = await client.GetFromJsonAsync<VendorDto>($"api/vendor/{id}");
            if (vendor == null) return NotFound();
            return View(vendor);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromForm] int vendorId)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.DeleteAsync($"api/vendor/{vendorId}");

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to delete vendor");
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Vendor/DetailsPartial/5
        //public async Task<IActionResult> DetailsPartial(long id)
        //{
        //    var client = CreateAuthorizedClient();
        //    var vendor = await client.GetFromJsonAsync<VendorDto>($"api/vendor/{id}");
        //    if (vendor == null)
        //        return NotFound();

        //    return PartialView("~/Views/Shared/_VendorDetailsPartial.cshtml", vendor);
        //}
        // GET: Vendor/DetailsPartial/5
        public async Task<IActionResult> DetailsPartial(long id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var vendor = await client.GetFromJsonAsync<VendorDto>($"api/vendor/{id}");

                if (vendor == null)
                    return NotFound();

                return PartialView("~/Views/Shared/_VendorDetailsPartial.cshtml", vendor);
            }
            catch (HttpRequestException)
            {
                //_logger.LogError(ex, "Failed to load vendor details for ID {VendorId}", id);
                ViewBag.ErrorMessage = "Unable to load vendor details at the moment. Please try again later.";
                return PartialView("~/Views/Shared/_ErrorPartial.cshtml");
            }            
        }


 
    }
}
