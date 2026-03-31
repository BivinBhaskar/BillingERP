
using BillingERP.Lib.Enums;

namespace BillingERP.Lib.Dtos
{

        public class ProductConversionDto
        {
            public int ProductConversionID { get; set; }

            public int FromProductID { get; set; }
            public int ToProductID { get; set; }

            public int FromQty { get; set; }
            public int ToQty { get; set; }

            public decimal ConversionCost { get; set; }
            public ProductSize FromSize { get; set; }
            public ProductSize ToSize { get; set; }
            public decimal FromPurchasePrice { get; set; }
            public decimal ToPurchasePrice { get; set; }
            public decimal SalePrice { get; set; }


            public DateTime ConversionDate { get; set; } = DateTime.Now;
        }

}