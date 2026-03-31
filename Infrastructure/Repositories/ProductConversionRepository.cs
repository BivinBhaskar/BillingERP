using BillingERP.Domain.Entities;
using BillingERP.Domain.Enums;
using BillingERP.Domain.Interfaces;
using BillingERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.Infrastructure.Repositories
{
    public class ProductConversionRepository : IProductConversionRepository
    {
        private readonly BillingContext _ctx;

        public ProductConversionRepository(BillingContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<bool> ConvertAsync(
            int fromProductId,
            ProductSize fromSize,
            decimal fromQty,
            int toProductId,
            ProductSize toSize,
            decimal toQty,
            decimal conversionCost,
            decimal toPurchasePrice,
            decimal salePrice,
            DateTime conversionDate)
        {
            var strategy = _ctx.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _ctx.Database.BeginTransactionAsync();
                try
                {
                    var fromProduct = await _ctx.Product.FindAsync(fromProductId);
                    var toProduct = await _ctx.Product.FindAsync(toProductId);

                    if (fromProduct == null || toProduct == null)
                        return false;

                    var fromVariant = await _ctx.ProductVariants
                        .FirstOrDefaultAsync(v =>
                            v.ProductID == fromProductId &&
                            v.Size == fromSize);

                    if (fromVariant == null)
                        throw new Exception("Source variant not found.");

                    if (fromVariant.Quantity < fromQty)
                        throw new Exception("Insufficient stock.");

                    var toVariant = await _ctx.ProductVariants
                        .FirstOrDefaultAsync(v =>
                            v.ProductID == toProductId &&
                            v.Size == toSize);

                    if (toVariant == null)
                    {
                        toVariant = new ProductVariant
                        {
                            ProductID = toProductId,
                            Size = toSize,
                            Quantity = 0
                        };

                        _ctx.ProductVariants.Add(toVariant);
                    }

                    fromVariant.Quantity -= fromQty;
                    toVariant.Quantity += toQty;

                    if (salePrice > 0)
                        toProduct.Price = salePrice;

                    toProduct.PurchasePrice = toPurchasePrice;

                    _ctx.ProductConversion.Add(new ProductConversion
                    {
                        FromProductID = fromProductId,
                        FromSize = fromSize,
                        ToProductID = toProductId,
                        ToSize = toSize,
                        FromQty = fromQty,
                        ToQty = toQty,
                        ConversionCost = conversionCost,
                        ConversionDate = conversionDate
                    });

                    await _ctx.SaveChangesAsync();
                    await tx.CommitAsync();

                    return true;
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }
            });
        }
    }
}