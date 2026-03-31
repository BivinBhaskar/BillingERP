using BillingERP.Application.DTOs;
using BillingERP.Domain.Enums;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BillingERP.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private JsonSerializerOptions GetJsonOptions()
        {
            return new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };
        }

   
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            try
            {
                var options = GetJsonOptions();

                var response = await client.GetAsync("api/product");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var products = JsonSerializer.Deserialize<IEnumerable<ProductDto>>(json, options);

                var sortedProducts = products?.OrderBy(p => p.ProductID).ToList()
                                     ?? new List<ProductDto>();

                return View(sortedProducts);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(new List<ProductDto>());
            }
        }

    
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var options = GetJsonOptions();

            var response = await client.GetAsync($"api/product/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<ProductDto>(json, options);

            if (product == null) return NotFound();
            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadEnumDropdowns();
            return View(new ProductDto());
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDto model)
        {
            if (!ModelState.IsValid)
            {
                LoadEnumDropdowns();
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            var options = GetJsonOptions();
            var response = await client.PostAsJsonAsync("api/product", model, options);
           
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Product created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to create Product.");
            LoadEnumDropdowns();
            return View(model);
        }

      
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var options = GetJsonOptions();

            var response = await client.GetAsync($"api/product/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<ProductDto>(json, options);

            if (product == null) return NotFound();

            LoadEnumDropdowns();
            return View(product);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductDto model)
        {
            if (!ModelState.IsValid)
            {
                LoadEnumDropdowns();
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("ApiClient");
            var options = GetJsonOptions();

            var response = await client.PutAsJsonAsync($"api/product/{id}", model, options);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to update Product.");
            LoadEnumDropdowns();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var options = GetJsonOptions();

            var response = await client.GetAsync($"api/product/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<ProductDto>(json, options);

            if (product == null) return NotFound();
            return View(product);
        }

   
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int productId)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var response = await client.DeleteAsync($"api/product/{productId}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Failed to delete product.");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ExportToExcel()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var options = GetJsonOptions();

            var response = await client.GetAsync("api/product");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<IEnumerable<ProductDto>>(json, options);

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Products");

            string[] headers = { "ID", "Name", "Category", "Brand", "Color", "Gender", "Price", "Purchase Price", "Quantity", "SKU", "Status", "ReorderLevel", "CreatedDate" };

            for (int i = 0; i < headers.Length; i++)
                ws.Cell(1, i + 1).Value = headers[i];

            int row = 2;
            foreach (var p in products)
            {
                ws.Cell(row, 1).Value = p.ProductID;
                ws.Cell(row, 2).Value = p.Name;
                ws.Cell(row, 3).Value = p.Category.ToString();
                ws.Cell(row, 4).Value = p.Brand;
                ws.Cell(row, 5).Value = p.Color;
                ws.Cell(row, 6).Value = p.Gender.ToString();
                ws.Cell(row, 7).Value = p.Price;
                ws.Cell(row, 8).Value = p.PurchasePrice;
                ws.Cell(row, 9).Value = p.Variants.Sum(v => v.Quantity);
                ws.Cell(row, 10).Value = p.SKU;
                ws.Cell(row, 11).Value = p.Status.ToString();
                ws.Cell(row, 12).Value = p.ReorderLevel;
                ws.Cell(row, 13).Value = p.CreatedDate?.ToString("dd-MM-yyyy");
                row++;
            }

            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ProductList.xlsx");
        }
        [HttpGet]
        public async Task<IActionResult> ExportToPdf()
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var options = GetJsonOptions();

            var response = await client.GetAsync("api/product");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<IEnumerable<ProductDto>>(json, options);

            using var stream = new MemoryStream();
            Document pdfDoc = new Document(PageSize.A4.Rotate(), 25, 25, 40, 40);
            PdfWriter.GetInstance(pdfDoc, stream);
            pdfDoc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            pdfDoc.Add(new Paragraph("Product List", titleFont) { Alignment = Element.ALIGN_CENTER });
            pdfDoc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(8) { WidthPercentage = 100 };
            string[] headers = { "Name", "Category", "Brand", "Color", "Gender", "Price", "Qty", "Status" };

            foreach (var h in headers)
            {
                var cell = new PdfPCell(new Phrase(h, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11)))
                {
                    BackgroundColor = new BaseColor(230, 230, 230),
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(cell);
            }

            foreach (var p in products)
            {
                table.AddCell(p.Name);
                table.AddCell(p.Category.ToString());
                table.AddCell(p.Brand ?? "");
                table.AddCell(p.Color ?? "");
                table.AddCell(p.Gender.ToString());
                table.AddCell(p.Price.ToString("0.00"));
                table.AddCell(p.Variants.Sum(v => v.Quantity).ToString());
                table.AddCell(p.Status.ToString());
            }

            pdfDoc.Add(table);
            pdfDoc.Close();

            return File(stream.ToArray(), "application/pdf", "ProductList.pdf");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportFromExcel(IFormFile excelFile)
        {
            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["Error"] = "Please upload a valid Excel file.";
                return RedirectToAction(nameof(Index));
            }

            var client = _httpClientFactory.CreateClient("ApiClient");

            using var stream = new MemoryStream();
            await excelFile.CopyToAsync(stream);

            using var workbook = new XLWorkbook(stream);
            var ws = workbook.Worksheet(1);
            var rows = ws.RangeUsed().RowsUsed().Skip(1);

            foreach (var r in rows)
            {
                if (r.Cell(2).IsEmpty()) continue;

                var dto = new ProductDto
                {
                    Name = r.Cell(2).GetValue<string>(),
                    Category = Enum.Parse<ProductCategory>(r.Cell(3).GetValue<string>()),
                    Brand = r.Cell(4).GetValue<string>(),
                    Color = r.Cell(5).GetValue<string>(),
                    Gender = Enum.Parse<GenderType>(r.Cell(6).GetValue<string>()),
                    Price = r.Cell(7).GetValue<decimal>(),
                    PurchasePrice = r.Cell(8).GetValue<decimal>(),
                    Quantity = r.Cell(9).GetValue<int>(),
                    SKU = r.Cell(10).GetValue<string>(),
                    Status = Enum.Parse<Status>(r.Cell(11).GetValue<string>()),
                    ReorderLevel = r.Cell(12).GetValue<int>(),
                    CreatedDate = DateTime.Now
                };

                await client.PostAsJsonAsync("api/product", dto);
            }

            TempData["Success"] = "Products imported successfully!";
            return RedirectToAction(nameof(Index));
        }

        private void LoadEnumDropdowns()
        {
            ViewBag.Categories = Enum.GetValues(typeof(ProductCategory))
                .Cast<ProductCategory>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                })
                .ToList();

            ViewBag.Genders = Enum.GetValues(typeof(GenderType))
                .Cast<GenderType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                })
                .ToList();

            ViewBag.Statuses = Enum.GetValues(typeof(Status))
                .Cast<Status>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.ToString()
                })
                .ToList();

            ViewBag.Sizes = Enum.GetValues(typeof(ProductSize))
                .Cast<ProductSize>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(), // S, M, _28
                    Text = e.ToString().StartsWith("_")
                        ? e.ToString().Substring(1)
                        : e.ToString()
                })
                .ToList();
        }

    }
}
