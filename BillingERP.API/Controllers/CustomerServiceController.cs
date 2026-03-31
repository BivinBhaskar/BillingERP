using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
        {
            var customers = await _service.GetAllAsync();
            return Ok(customers);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerDto>> GetById(int id)
        {
            var customer = await _service.GetByIdAsync(id);
            if (customer == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create([FromBody] CustomerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.CustomerId }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedCustomer = await _service.UpdateAsync(id, dto);

            if (updatedCustomer == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(updatedCustomer);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { Message = "Product Not Found" });
            return Ok("Customer Deletes Succesfully");
        }

        //    [HttpGet("searchbymobile")]
        //    public async Task<IActionResult> SearchByMobile([FromQuery] string mobile)
        //    {
        //        if (string.IsNullOrWhiteSpace(mobile))
        //            return BadRequest("Mobile is required");

        //        var customer = await _service.GetByMobileAsync(mobile);
        //        if (customer == null)
        //            return NotFound();

        //        return Ok(customer);
        //    }

        //    // ⭐ Quick add customer without full form
        //    [HttpPost("createquick")]
        //    public async Task<IActionResult> CreateQuick([FromBody] QuickCustomerRequest req)
        //    {
        //        if (string.IsNullOrWhiteSpace(req.Phone) || string.IsNullOrWhiteSpace(req.CustomerName))
        //            return BadRequest("Mobile & Name required");

        //        // Prevent duplicates
        //        if (await _service.ExistsByMobileAsync(req.Phone))
        //            return Conflict(new { message = "Mobile already exists" });

        //        var created = await _service.CreateQuickAsync(req.Phone, req.CustomerName, req.Address);

        //        return Ok(created);
        //    }
    }
}

