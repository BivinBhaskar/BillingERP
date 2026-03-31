using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Rendering;
using BillingERP.Application.DTOs;

namespace BillingERP.MVC.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ExpenseController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiClient");

                var json = await client.GetStringAsync("api/expense");

                // 🔥 Fix invalid enum values
                json = json.Replace("\"size\":0", "\"size\":\"Unknown\"");

                var expenses = JsonSerializer.Deserialize<IEnumerable<ExpenseDto>>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                    });

                var sortedExpenses = expenses?
                    .OrderBy(e => e.ExpenseID)
                    .ToList();

                return View(sortedExpenses);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<ExpenseDto>());
            }
        }



        //public async Task<IActionResult> Create()
        //{
        //    var client = _httpClientFactory.CreateClient("ApiClient");

        //    var vendors = await client.GetFromJsonAsync<List<VendorDto>>("api/vendor")
        //                 ?? new List<VendorDto>();

        //    ViewBag.Vendors = vendors.Select(v => new SelectListItem
        //    {
        //        Value = v.VendorID.ToString(),
        //        Text = v.VendorName
        //    }).ToList();

        //    return View(new ExpenseDto { Date = DateTime.UtcNow });
        //}



        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(ExpenseDto model, string ItemsJson)
        //{
        //    // 1. Convert ItemsJson → List
        //    model.Items = !string.IsNullOrEmpty(ItemsJson)
        //        ? System.Text.Json.JsonSerializer.Deserialize<List<StockDto>>(ItemsJson,
        //              new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new()
        //        : new();

        //    // 2. Fix missing fields BEFORE validation
        //    if (model.PaymentStatus == null)
        //        model.PaymentStatus = "Pending";

        //    if (model.IsActive == false)
        //        model.IsActive = true;

        //    // 3. **Reset ModelState after fixing fields**
        //    ModelState.Clear();

        //    TryValidateModel(model);

        //    if (!ModelState.IsValid)
        //    {
        //        var client = _httpClientFactory.CreateClient("ApiClient");
        //        var vendors = await client.GetFromJsonAsync<List<VendorDto>>("api/vendor");
        //        ViewBag.Vendors = new SelectList(vendors, "VendorID", "VendorName", model.VendorID);
        //        return View(model);
        //    }

        //    // 4. Call API
        //    var apiClient = _httpClientFactory.CreateClient("ApiClient");
        //    var response = await apiClient.PostAsJsonAsync("api/expense", model);

        //    if (response.IsSuccessStatusCode)
        //        return RedirectToAction(nameof(Index));

        //    // show error message from API
        //    var error = await response.Content.ReadAsStringAsync();
        //    ModelState.AddModelError("", $"API Error: {error}");

        //    // reload vendors
        //    var vendorsReload = await apiClient.GetFromJsonAsync<List<VendorDto>>("api/vendor");
        //    ViewBag.Vendors = new SelectList(vendorsReload, "VendorID", "VendorName", model.VendorID);

        //    return View(model);
        //}

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            var vendors = await client.GetFromJsonAsync<List<VendorDto>>("api/vendor")
                         ?? new List<VendorDto>();

            ViewBag.Vendors = vendors.Select(v => new SelectListItem
            {
                Value = v.VendorID.ToString(),
                Text = v.VendorName
            }).ToList();

            return View(new ExpenseDto { Date = DateTime.UtcNow });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ExpenseDto model, string ItemsJson)
        {
            model.Items = JsonSerializer.Deserialize<List<StockDto>>(ItemsJson,
                new JsonSerializerOptions
                {
                     PropertyNameCaseInsensitive = true,
                     Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                }) ?? 
            new();


            if (model.PaymentStatus == null)
                model.PaymentStatus = "Pending";

            model.IsActive = true;

            ModelState.Clear();
            TryValidateModel(model);

            if (!ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient("ApiClient");
                var vendors = await client.GetFromJsonAsync<List<VendorDto>>("api/vendor");

                // FIXED ✔
                ViewBag.Vendors = vendors.Select(v => new SelectListItem
                {
                    Value = v.VendorID.ToString(),
                    Text = v.VendorName
                }).ToList();

                return View(model);
            }

            var apiClient = _httpClientFactory.CreateClient("ApiClient");
            var response = await apiClient.PostAsJsonAsync("api/expense", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", $"API Error: {error}");

            var vendorsReload = await apiClient.GetFromJsonAsync<List<VendorDto>>("api/vendor");

            // FIXED ✔
            ViewBag.Vendors = vendorsReload.Select(v => new SelectListItem
            {
                Value = v.VendorID.ToString(),
                Text = v.VendorName
            }).ToList();

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> CreateExpense()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            var vendors = await client.GetFromJsonAsync<List<VendorDto>>("api/vendor")
                         ?? new List<VendorDto>();

            ViewBag.Vendors = vendors.Select(v => new SelectListItem
            {
                Value = v.VendorID.ToString(),
                Text = v.VendorName
            }).ToList();

            return View(new ExpenseDto { Date = DateTime.UtcNow , PaymentStatus = "Completed"});
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateExpense(ExpenseDto model)
        {
            model.Items = new List<StockDto>();

            model.PaymentStatus ??= "Paid";
            model.IsActive = true;

            if (!ModelState.IsValid)
            {
                await LoadVendors(model.VendorID);
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.PostAsJsonAsync("api/expense", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            // Show API error
            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError("", "API Error: " + error);

            await LoadVendors(model.VendorID);
            return View(model);
        }





        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            var json = await client.GetStringAsync($"api/expense/{id}");

            var expense = System.Text.Json.JsonSerializer.Deserialize<ExpenseDto>(
                json,
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                }
            );

            if (expense == null) return NotFound();

            var vendorsJson = await client.GetStringAsync("api/vendor");

            var vendors = System.Text.Json.JsonSerializer.Deserialize<List<VendorDto>>(
                vendorsJson,
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                }
            );

            ViewBag.Vendors = new SelectList(vendors, "VendorID", "VendorName", expense.VendorID);

            return View(expense);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, ExpenseDto model)
        {
            model.Items = JsonSerializer.Deserialize<List<StockDto>>(model.ItemsJson,
                 new JsonSerializerOptions
                 {
                    PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                  });

            model.PaymentStatus ??= "Pending";
            model.IsActive = true;

            ModelState.Clear();
            TryValidateModel(model);

            if (!ModelState.IsValid)
            {
                await LoadVendors(model.VendorID);
                return View(model);
            }

            var api = _httpClientFactory.CreateClient("ApiClient");
            var response = await api.PutAsJsonAsync($"api/expense/{id}", model);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update expense.");
            await LoadVendors(model.VendorID);
            return View(model);
        }
        private async Task LoadVendors(long selectedVendor)
        {
            var api = _httpClientFactory.CreateClient("ApiClient");
            var vendors = await api.GetFromJsonAsync<List<VendorDto>>("api/vendor");
            ViewBag.Vendors = new SelectList(vendors, "VendorID", "VendorName", selectedVendor);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var expense = await client.GetFromJsonAsync<ExpenseDto>($"api/expense/{id}");
            if (expense == null)
                return NotFound();

            return View(expense);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed([FromForm] long expenseId)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.DeleteAsync($"api/expense/{expenseId}");

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to delete expense");
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var expenses = await client.GetFromJsonAsync<IEnumerable<ExpenseDto>>("api/expense");

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Expenses");

            // Header Row
            string[] headers = { "ID", "Vendor Name", "Date", "Description", "Amount", "Payment Type", "Payer Name", "Payment Status", "Status", "Comments" };
            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            ws.Range("A1:J1").Style.Font.Bold = true;
            ws.Range("A1:J1").Style.Fill.BackgroundColor = XLColor.LightGray;

            // Data Rows
            int row = 2;
            foreach (var e in expenses)
            {
                ws.Cell(row, 1).Value = e.ExpenseID;
                ws.Cell(row, 2).Value = e.VendorName;
                ws.Cell(row, 3).Value = e.Date.ToString("dd-MM-yyyy");
                ws.Cell(row, 4).Value = e.Description;
                ws.Cell(row, 5).Value = e.Amount;
                ws.Cell(row, 6).Value = e.PaymentType;
                ws.Cell(row, 7).Value = e.PayerName;
                ws.Cell(row, 8).Value = e.PaymentStatus;
                ws.Cell(row, 9).Value = e.IsActive ? "Active" : "Inactive";
                ws.Cell(row, 10).Value = e.Comments;
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ExpenseList.xlsx");
        }


        public async Task<IActionResult> DetailsPartial(long id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var expense = await client.GetFromJsonAsync<ExpenseDto>($"api/expense/{id}");

                if (expense == null)
                    return NotFound();

                return PartialView("~/Views/Shared/_ExpenseDetailsPartial.cshtml", expense);
            }   
            catch (HttpRequestException)
            {
                //_logger.LogError(ex, "Failed to load vendor details for ID {VendorId}", id);
                ViewBag.ErrorMessage = "Unable to load expense details at the moment. Please try again later.";
                return PartialView("~/Views/Shared/Error.cshtml");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostToAccounts(long expenseId)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            var response = await client.PostAsync($"api/expense/{expenseId}/post", null);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to post expense to accounts.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}