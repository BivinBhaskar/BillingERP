using BillingERP.Application.DTOs;
using BillingERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<ProductDto?> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(ProductDto productDto);
        Task<ProductDto?> UpdateAsync(int id, ProductDto productDto);
        Task<bool> DeleteAsync(int productId);

        // 🧾 Dashboard helper
        Task<IEnumerable<ProductDto>> GetLowStockProductsAsync(int threshold = 5);
        Task<IEnumerable<Product>> SearchAsync(string searchTerm);

    }
}
