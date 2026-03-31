using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;

namespace BillingERP.BL.Services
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
