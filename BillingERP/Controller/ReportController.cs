using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace BillingERP.MVC.Controllers
{
    [Authorize]
    public class ReportController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ReportController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // =========================
        // TRIAL BALANCE
        // GET: /Report/TrialBalance?from=2025-01-01&to=2025-12-31
        // =========================
        public async Task<IActionResult> TrialBalance(DateTime? from = null, DateTime? to = null)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");

            var start = from ?? new DateTime(DateTime.Today.Year, 1, 1);
            var end = to ?? DateTime.Today;

            if (end < start)
            {
                ModelState.AddModelError("", "'To date must be >= From date'");
            }

            try
            {
                var url = $"api/reports/trialbalance?from={start:yyyy-MM-dd}&to={end:yyyy-MM-dd}";
                var accounts = await client.GetFromJsonAsync<IEnumerable<AccountDto>>(url);

                ViewBag.From = start;
                ViewBag.To = end;

                return View(accounts?.OrderBy(a => a.AccountCode).ToList() ?? new List<AccountDto>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load Trial Balance: {ex.Message}";
                return View(new List<AccountDto>());
            }
        }

        // =========================
        // DAY BOOK
        // GET: /Report/DayBook?date=2025-12-10
        // =========================
        public async Task<IActionResult> DayBook(DateTime? date = null)
        {
            var client = _httpClientFactory.CreateClient("ApiClient");
            var selectedDate = date ?? DateTime.Today;

            try
            {
                var url = $"api/reports/daybook?date={selectedDate:yyyy-MM-dd}";
                var lines = await client.GetFromJsonAsync<List<JournalLineDto>>(url)
                            ?? new List<JournalLineDto>();

                ViewBag.Date = selectedDate;

                return View(lines);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load Day Book: {ex.Message}";
                ViewBag.Date = selectedDate;
                return View(new List<JournalLineDto>());
            }
        }


        // =========================
        // LEDGER
        // GET: /Report/Ledger/123?from=2025-01-01&to=2025-12-31
        // =========================
        public async Task<IActionResult> Ledger(int? id, DateTime? from = null, DateTime? to = null)
        {
            id ??= 1;
            var client = _httpClientFactory.CreateClient("ApiClient");

            // -----------------------------
            // Load Accounts for Dropdown
            // -----------------------------
            var accounts = await client.GetFromJsonAsync<List<AccountDto>>("api/reports/dropdown")
                           ?? new List<AccountDto>();
            int selectedAccountId = id ?? 1;

            ViewBag.Accounts = accounts;
            ViewBag.SelectedAccountId = id;

            // -----------------------------
            // Date Range
            // -----------------------------
            var start = from ?? new DateTime(DateTime.Today.Year, 1, 1);
            var end = to ?? DateTime.Today;

            if (end < start)
            {
                ModelState.AddModelError("", "'To date must be >= From date'");
                return View(new List<JournalLineDto>());
            }

            try
            {
                // -----------------------------
                // Fetch Ledger Data
                // -----------------------------
                var url = $"api/reports/ledger/{id}?from={start:yyyy-MM-dd}&to={end:yyyy-MM-dd}";

                var lines = await client.GetFromJsonAsync<List<JournalLineDto>>(url)
                            ?? new List<JournalLineDto>();

                // -----------------------------
                // Running Balance (Debit - Credit)
                // -----------------------------
                decimal running = 0m;
                var runningMap = new Dictionary<long, decimal>();

                foreach (var l in lines)
                {
                    running += (l.Debit - l.Credit);
                    runningMap[l.JournalLineID] = running;
                }

                // -----------------------------
                // ViewBag Assignments
                // -----------------------------
                ViewBag.RunningBalances = runningMap;
                ViewBag.From = start;
                ViewBag.To = end;

                var selectedAccount = accounts.FirstOrDefault(a => a.AccountID == id);
                ViewBag.AccountCode = selectedAccount?.AccountCode ?? "";
                ViewBag.AccountName = selectedAccount?.Name ?? "";

                return View(lines);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unable to load Ledger: {ex.Message}";
                return View(new List<JournalLineDto>());
            }
        }

    }
}