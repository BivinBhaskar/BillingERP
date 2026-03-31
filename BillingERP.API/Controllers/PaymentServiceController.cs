using Microsoft.AspNetCore.Mvc;
using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IAccountingPostingService _accountingPostingService;


        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetAll()
        {
            var payments = await _paymentService.GetAllAsync();
            return Ok(payments);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PaymentDto>> GetById(int id)
        {
            var payment = await _paymentService.GetByIDAsync(id);
            if (payment == null)
                return NotFound(new { message = "Payment not found" });

            return Ok(payment);
        }

        //[HttpPost]
        //public async Task<ActionResult<PaymentDto>> Create([FromBody] PaymentDto dto)
        //{
        //    if (!ModelState.IsValid)
        //        return BadRequest(ModelState);

        //    var created = await _paymentService.CreateAsync(dto);

        //    return CreatedAtAction(nameof(GetById), new { id = created.PaymentID }, created);
        //}
        [HttpPost]
        public async Task<ActionResult<PaymentDto>> Create([FromBody] PaymentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // PaymentService will auto-post internally
            var created = await _paymentService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = created.PaymentID },
                created);
        }



        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PaymentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedPayment = await _paymentService.UpdateAsync(id, dto);

            if (updatedPayment == null)
                return NotFound(new { message = "Payment not found" });

            return Ok(updatedPayment);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _paymentService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Payment not found" });

            return Ok(new { message = "Payment deleted successfully" });
        }

        [HttpGet("dailyincome")]
        public async Task<IActionResult> GetDailyIncome([FromQuery] int days = 7)
        {
            var data = await _paymentService.GetDailyIncomeAsync(days);
            return Ok(data);
        }
        // =========================
        // POST TO ACCOUNTS
        // =========================
        [HttpPost("{id:long}/post")]
        public async Task<IActionResult> PostToAccounts(long id)
        {
            try
            {
                await _accountingPostingService.PostPaymentAsync(
                    id,
                    User.Identity?.Name ?? "system");

                return Ok(new { message = "Payment posted to accounts successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
