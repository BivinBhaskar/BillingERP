using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using BillingERP.Infrastructure.Persistence;

namespace BillingERP.Presentation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IAccountingReportService _reportService;
        private readonly BillingContext _context;

        public ReportsController(IAccountingReportService reportService)
        {
            _reportService = reportService;
        }

        // =========================
        // TRIAL BALANCE
        // =========================
        // GET: /api/reports/trialbalance?from=2025-01-01&to=2025-12-31
        [HttpGet("trialbalance")]
        public async Task<ActionResult<List<AccountDto>>> GetTrialBalance(
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            if (to < from)
                return BadRequest(new { Message = "'to' date must be >= 'from' date." });

            var list = await _reportService.TrialBalanceAsync(from, to);
            return Ok(list);
        }

        // =========================
        // DAY BOOK
        // =========================
        // GET: /api/reports/daybook?date=2025-12-10
        [HttpGet("daybook")]
        public async Task<ActionResult<List<JournalLineDto>>> GetDayBook([FromQuery] DateTime? date = null)
        {
            var selectedDate = date ?? DateTime.Today;

            var list = await _reportService.DayBookAsync(selectedDate);
            return Ok(list);
        }


        // =========================
        // LEDGER
        // =========================
        // GET: /api/reports/ledger/123?from=2025-01-01&to=2025-12-31
        //[HttpGet("ledger/{accountId:int}")]
        //public async Task<ActionResult<List<JournalLineDto>>> GetLedger(int accountId,[FromQuery] DateTime from,[FromQuery] DateTime to)
        //{
        //    if (to < from)
        //        return BadRequest(new { Message = "'to' date must be >= 'from' date." });

        //    var list = await _reportService.LedgerAsync(accountId, from, to);
        //    return Ok(list);
        //}
        [HttpGet("ledger/{accountId:int}")]
        public async Task<ActionResult<List<JournalLineDto>>> GetLedger(int accountId, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
        {
            // Default Financial Year (ERP standard)
            var start = from ?? new DateTime(DateTime.Today.Year, 1, 1);
            var end = to ?? DateTime.Today;

            if (end < start)
                return BadRequest(new { Message = "'to' date must be >= 'from' date." });

            var list = await _reportService.LedgerAsync(accountId, start, end);

            // Always return OK (even if empty)
            return Ok(list ?? new List<JournalLineDto>());
        }


        [HttpGet("dropdown")]
        public async Task<ActionResult<IEnumerable<AccountDto>>> GetActiveAccountsAsync()
        {
            var accounts = await _reportService.GetActiveAccountsAsync();
            return Ok(accounts);
        }



    }
}