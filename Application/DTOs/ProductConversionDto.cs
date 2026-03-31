using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Domain.Enums;

namespace BillingERP.Application.DTOs
{
    public class ProductConversionDto
    {
        public int ProductConversionID { get; set; }

        public int FromProductID { get; set; }
        public int ToProductID { get; set; }

        public decimal FromQty { get; set; }
        public decimal ToQty { get; set; }

        public decimal ConversionCost { get; set; }
        public ProductSize FromSize { get; set; }
        public ProductSize ToSize { get; set; }
        public decimal FromPurchasePrice { get; set; }
        public decimal ToPurchasePrice { get; set; }
        public decimal SalePrice { get; set; }


        public DateTime ConversionDate { get; set; } = DateTime.Now;
    }
}
