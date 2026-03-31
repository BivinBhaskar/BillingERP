using AutoMapper;
using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Entities;
using BillingERP.Domain.Enums;
using BillingERP.Domain.Interfaces;

namespace BillingERP.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var products = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto> CreateAsync(ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            product.CreatedDate = DateTime.UtcNow;
            product.Status = Status.Active;
            product.ReorderLevel ??= 5;

            product.Variants = dto.Variants.Select(v => new ProductVariant
            {
                Size = v.Size,
                Quantity = v.Quantity
            }).ToList();

            decimal totalQty = product.Variants.Sum(v => v.Quantity);

            product.Status = totalQty <= (product.ReorderLevel ?? 5)
                ? Status.LowStock
                : Status.Active;

            var created = await _repository.CreateAsync(product);

            return _mapper.Map<ProductDto>(created);
        }

        public async Task<ProductDto?> UpdateAsync(int id, ProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
            product.ProductID = id;

            decimal totalQty = dto.Variants.Sum(v => v.Quantity);

            product.Status = totalQty <= (product.ReorderLevel ?? 5)
                ? Status.LowStock
                : Status.Active;

            var updated = await _repository.UpdateAsync(product);

            return updated == null ? null : _mapper.Map<ProductDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold = 5)
        {
            var products = await _repository.GetLowStockAsync(threshold);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
        {
            return await _repository.SearchAsync(searchTerm);
        }
    }
}