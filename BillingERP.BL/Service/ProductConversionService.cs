//using AutoMapper;
//using BillingERP.DL.Data;
//using BillingERP.Lib.Dtos;
//using BillingERP.Lib.Models;
//using Microsoft.EntityFrameworkCore;

//namespace BillingERP.BL.Services
//{
//    public class ProductConversionService : IProductConversionService
//    {
//        private readonly BillingContext _ctx;
//        private readonly IMapper _mapper;

//        public ProductConversionService(BillingContext ctx, IMapper mapper)
//        {
//            _ctx = ctx;
//            _mapper = mapper;
//        }

//        public async Task<bool> CreateAsync(ProductConversionDto dto)
//        {
//            using var tx = await _ctx.Database.BeginTransactionAsync();

//            var from = await _ctx.Product.FindAsync(dto.FromProductID);
//            var to = await _ctx.Product.FindAsync(dto.ToProductID);

//            if (from == null || to == null)
//                return false;


//            from.Quantity -= dto.FromQty;
//            if (from.Quantity < 0)
//                from.Quantity = 0;

//            from.Status = "Active";

//            to.Quantity += dto.ToQty;

//            to.Status = "Active";

//            decimal newPurchasePrice = dto.ToPurchasePrice;
//            to.PurchasePrice = newPurchasePrice;

//            if (dto.SalePrice > 0)
//                to.Price = dto.SalePrice;
//            var conv = new ProductConversion
//            {
//                FromProductID = dto.FromProductID,
//                ToProductID = dto.ToProductID,
//                FromQty = dto.FromQty,
//                ToQty = dto.ToQty,
//                ConversionCost = dto.ConversionCost,
//                FromPurchasePrice = from.PurchasePrice ?? 0,
//                ToPurchasePrice = newPurchasePrice,
//                ConversionDate = dto.ConversionDate
//            };

//            _ctx.ProductConversion.Add(conv);

//            await _ctx.SaveChangesAsync();
//            await tx.CommitAsync();

//            return true;
//        }


//    }
//}




using AutoMapper;
using BillingERP.DL.Data;
using BillingERP.Lib.Dtos;
using BillingERP.Lib.Models;
using BillingERP.Lib.Enums;
using Microsoft.EntityFrameworkCore;

namespace BillingERP.BL.Services
{
    public class ProductConversionService : IProductConversionService
    {
        private readonly BillingContext _ctx;
        private readonly IMapper _mapper;

        public ProductConversionService(BillingContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        public async Task<bool> CreateAsync(ProductConversionDto dto)
        {
            var strategy = _ctx.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                using var tx = await _ctx.Database.BeginTransactionAsync();
                try
                {
                    var fromProduct = await _ctx.Product.FindAsync(dto.FromProductID);
                    var toProduct = await _ctx.Product.FindAsync(dto.ToProductID);

                    if (fromProduct == null || toProduct == null)
                        return false;

                    // 🔻 Get source variant
                    var fromVariant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
                        v.ProductID == dto.FromProductID &&
                        v.Size == dto.FromSize);

                    if (fromVariant == null)
                        throw new Exception("Source variant not found.");

                    if (fromVariant.Quantity < dto.FromQty)
                        throw new Exception("Insufficient stock for conversion.");

                    // 🔺 Get destination variant
                    var toVariant = await _ctx.ProductVariants.FirstOrDefaultAsync(v =>
                        v.ProductID == dto.ToProductID &&
                        v.Size == dto.ToSize);

                    if (toVariant == null)
                    {
                        toVariant = new ProductVariant
                        {
                            ProductID = dto.ToProductID,
                            Size = dto.ToSize,
                            Quantity = 0
                        };
                        _ctx.ProductVariants.Add(toVariant);
                    }

                    // 🔄 Apply conversion
                    fromVariant.Quantity -= dto.FromQty;
                    toVariant.Quantity += dto.ToQty;

                    _ctx.ProductVariants.Update(fromVariant);
                    _ctx.ProductVariants.Update(toVariant);

                    // 💰 Update purchase & sale price
                    decimal newPurchasePrice = dto.ToPurchasePrice;
                    toProduct.PurchasePrice = newPurchasePrice;

                    if (dto.SalePrice > 0)
                        toProduct.Price = dto.SalePrice;

                    // 🔄 Update product statuses
                    var fromTotalStock = await _ctx.ProductVariants
                        .Where(v => v.ProductID == fromProduct.ProductID)
                        .SumAsync(v => v.Quantity);

                    fromProduct.Status = fromTotalStock <= (fromProduct.ReorderLevel ?? 5)
                        ? Status.LowStock
                        : Status.Active;

                    var toTotalStock = await _ctx.ProductVariants
                        .Where(v => v.ProductID == toProduct.ProductID)
                        .SumAsync(v => v.Quantity);

                    toProduct.Status = toTotalStock <= (toProduct.ReorderLevel ?? 5)
                        ? Status.LowStock
                        : Status.Active;

                    _ctx.Product.Update(fromProduct);
                    _ctx.Product.Update(toProduct);

                    // 🧾 Save conversion log
                    var conv = new ProductConversion
                    {
                        FromProductID = dto.FromProductID,
                        FromSize = dto.FromSize,
                        ToProductID = dto.ToProductID,
                        ToSize = dto.ToSize,
                        FromQty = dto.FromQty,
                        ToQty = dto.ToQty,
                        ConversionCost = dto.ConversionCost,
                        FromPurchasePrice = fromProduct.PurchasePrice ?? 0,
                        ToPurchasePrice = newPurchasePrice,
                        ConversionDate = dto.ConversionDate
                    };

                    _ctx.ProductConversion.Add(conv);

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
