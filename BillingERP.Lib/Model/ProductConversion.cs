using BillingERP.Lib.Enums;

namespace BillingERP.Lib.Models
{
    public class ProductConversion
    {
        public int ProductConversionID { get; set; }

        public int FromProductID { get; set; }   // which product you convert
        public int ToProductID { get; set; }     // converted into which product

        public int FromQty { get; set; }
        public int ToQty { get; set; }
        public decimal ConversionCost { get; set; }
        public ProductSize FromSize { get; set; }
        public ProductSize ToSize { get; set; }

        public decimal FromPurchasePrice { get; set; }
        public decimal ToPurchasePrice { get; set; }

        public DateTime ConversionDate { get; set; } = DateTime.Now;
    }
}   
