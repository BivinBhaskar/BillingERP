using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _vendorService;

        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendorDto>>> GetAll()
        {
            var vendors = await _vendorService.GetAllAsync();
            return Ok(vendors);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<VendorDto>> GetById(int id)
        {
            var vendor = await _vendorService.GetByIdAsync(id);
            if (vendor == null)
                return NotFound(new { message = "Vendor not found" });

            return Ok(vendor);
        }

        [HttpPost]
        public async Task<ActionResult<VendorDto>> Create([FromBody] VendorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _vendorService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.VendorID }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] VendorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedVendor = await _vendorService.UpdateAsync(id, dto);

            if (updatedVendor == null)
                return NotFound(new { message = "Vendor not found" });

            return Ok(updatedVendor);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _vendorService.DeleteAsync(id);
            if (!deleted) return NotFound(new { Message = "Vendor Not Found" });
            return Ok(new { Message = "Vendor Deleted Successfully" });
        }
    }
}