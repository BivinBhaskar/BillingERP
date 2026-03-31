using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ExpenseController : ControllerBase
{
    private readonly IExpenseService _expenseService;
    private readonly IAccountingPostingService _accountingPostingService;

    public ExpenseController(IExpenseService expenseService,IAccountingPostingService accountingPostingService)
    {
        _expenseService = expenseService;
        _accountingPostingService = accountingPostingService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetAll()
    {
        var expenses = await _expenseService.GetAllAsync();
        return Ok(expenses);
    }

    [HttpGet("{id:long}")]
    public async Task<ActionResult<ExpenseDto>> GetById(long id)
    {
        var expense = await _expenseService.GetByIdAsync(id);
        if (expense == null) return NotFound();
        return Ok(expense);
    }

    [HttpPost]
    public async Task<ActionResult<ExpenseDto>> Create([FromBody] ExpenseDto dto)
    {
        if (string.IsNullOrEmpty(dto.PaymentStatus))
            dto.PaymentStatus = "Pending";

        var created = await _expenseService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.ExpenseID }, created);
    }


    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, [FromBody] ExpenseDto dto)

    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var updated = await _expenseService.UpdateAsync(id, dto);
        if (updated == null) return NotFound();
        return Ok(updated);
    }


    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        var deleted = await _expenseService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return Ok(new { message = "Deleted" });
    }
    // =========================
    // POST TO ACCOUNTS
    // =========================
    [HttpPost("{id:long}/post")]
    public async Task<IActionResult> PostToAccounts(long id)
    {
        try
        {
            await _accountingPostingService.PostExpenseAsync(
                id,
                User.Identity?.Name ?? "system");

            return Ok(new { message = "Expense posted to accounts successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
