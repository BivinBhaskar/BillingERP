
using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Enums;
using BillingERP.Lib.Models;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class ProductService : IProductService
    {
        private readonly BillingContext _context;
        private readonly IMapper _mapper;

        public ProductService(BillingContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }


        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _context.Product
                .Include(p => p.Variants)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }


        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _context.Product
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateAsync(ProductDto productDto)
        {
            var product = _mapper.Map<Product>(productDto);

            product.CreatedDate = DateTime.UtcNow;
            product.Status = Status.Active;
            product.ReorderLevel ??= 5;

            // 🔥 Add variants (size-wise stock)
            product.Variants = productDto.Variants.Select(v => new ProductVariant
            {
                Size = v.Size,
                Quantity = v.Quantity
            }).ToList();

            // 🔥 Calculate total stock
            int totalQty = product.Variants.Sum(v => v.Quantity);

            // 🔥 Update status
            product.Status = totalQty <= (product.ReorderLevel ?? 5)
                ? Status.LowStock
                : Status.Active;

            _context.Product.Add(product);
            await _context.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto?> UpdateAsync(int id, ProductDto productDto)
        {
            var product = await _context.Product
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
                return null;

            // Update main fields
            _mapper.Map(productDto, product);

            // Remove old variants
            _context.ProductVariants.RemoveRange(product.Variants);


            product.Variants = productDto.Variants.Select(v => new ProductVariant
            {
                Size = v.Size,
                Quantity = v.Quantity,
                ProductID = product.ProductID
            }).ToList();


            // 🔥 Recalculate total quantity
            int totalQty = product.Variants.Sum(v => v.Quantity);
            product.Status = totalQty <= (product.ReorderLevel ?? 5)
                    ? Status.LowStock
                    : Status.Active;


            await _context.SaveChangesAsync();
            return _mapper.Map<ProductDto>(product);
        }


        public async Task<bool> DeleteAsync(int productId)
        {
            var existing = await _context.Product
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.ProductID == productId);

            if (existing == null)
                return false;

            _context.Product.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold = 5)
        {
            var products = await _context.Product
                .Include(p => p.Variants)
                .Where(p => p.Variants.Sum(v => v.Quantity) <= (p.ReorderLevel ?? threshold))
                .ToListAsync();

            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
        {
            return await _context.Product
                .Include(p => p.Variants)
                .Where(p => p.Name.Contains(searchTerm))
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
