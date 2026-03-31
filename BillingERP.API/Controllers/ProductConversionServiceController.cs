using Microsoft.AspNetCore.Mvc;
using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductConversionController : ControllerBase
    {
        private readonly IProductConversionService _service;

        public ProductConversionController(IProductConversionService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Convert(ProductConversionDto dto)
        {
            bool ok = await _service.CreateAsync(dto);
            if (!ok)
                return BadRequest("Conversion failed.");

            return Ok("Product Converted Successfully");
        }
    }
}
