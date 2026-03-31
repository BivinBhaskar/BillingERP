using BillingERP.Application.DTOs;
using BillingERP.Application.Interfaces;
using BillingERP.Domain.Interfaces;
using BillingERP.Domain.Enums;

namespace BillingERP.Application.Services
{
    public class ProductConversionService : IProductConversionService
    {
        private readonly IProductConversionRepository _repository;

        public ProductConversionService(
            IProductConversionRepository repository)
        {
            _repository = repository;
        }

        public Task<bool> CreateAsync(ProductConversionDto dto)
        {
            return _repository.ConvertAsync(
                dto.FromProductID,
                dto.FromSize,
                dto.FromQty,
                dto.ToProductID,
                dto.ToSize,
                dto.ToQty,
                dto.ConversionCost,
                dto.ToPurchasePrice,
                dto.SalePrice,
                dto.ConversionDate
            );
        }
    }
}