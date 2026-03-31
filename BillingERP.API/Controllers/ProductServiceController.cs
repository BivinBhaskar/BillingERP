using BillingERP.Application.Interfaces;
using BillingERP.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BillingERP.Presentation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

       
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var products = await _productService.GetAllAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    stack = ex.StackTrace
                });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _productService.GetByIdAsync(id);

            if (p == null)
                return NotFound(new { success = false, message = "Product not found" });

            return Ok(new
            {
                id = p.ProductID,
                name = p.Name,
                price = p.Price,
                purchasePrice = p.PurchasePrice ?? 0,

                variants = p.Variants.Select(v => new
                {
                    size = v.Size.ToString(),   // "M", "L", "XL"
                    quantity = v.Quantity
                }).ToList()
            });
        }



        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _productService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.ProductID }, new
            {
                success = true,
                message = "Product created successfully",
                data = created
            });
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedProduct = await _productService.UpdateAsync(id, dto);

            if (updatedProduct == null)
                return NotFound(new { success = false, message = "Product not found" });

            return Ok(new
            {
                success = true,
                message = "Product updated successfully",
                data = updatedProduct
            });
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { success = false, message = "Product not found" });

            return Ok(new
            {
                success = true,
                message = "Product deleted successfully"
            });
        }

     
        [HttpGet("lowstock")]
        public async Task<IActionResult> GetLowStock()
        {
            var lowStockProducts = await _productService.GetLowStockProductsAsync();

            if (!lowStockProducts.Any())
                return Ok(new
                {
                    success = true,
                    message = "All products are in sufficient stock",
                    items = new List<object>()
                });

            var result = lowStockProducts.Select(p => new
            {
                p.ProductID,
                p.Name,
                p.Category,
                p.Brand,
                p.Status,
                Variants = p.Variants.Select(v => new
                {
                    v.Size,
                    v.Quantity
                })
            });

            return Ok(new
            {
                success = true,
                count = result.Count(),
                items = result
            });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Ok(new List<object>());

            var products = await _productService.SearchAsync(q);

            var result = products.Select(p => new
            {
                id = p.ProductID,
                name = p.Name,
                price = p.Price,
                purchasePrice = p.PurchasePrice ?? 0,
                status = p.Status.ToString(),

                // ✅ Return size-wise stock
                variants = p.Variants.Select(v => new
                {
                    size = v.Size.ToString(),     // "M", "L", "XL"
                    quantity = v.Quantity
                }).ToList()
            });

            return Ok(result);
        }


    }
}


