using BillingERP.Lib.Enums;

namespace BillingERP.Lib.Models
{
    public class ProductVariant
    {
        public int ProductVariantId { get; set; }

        public ProductSize Size { get; set; }
        public int Quantity { get; set; }

        // Foreign Key
        public int ProductID { get; set; }

        // Navigation
        public Product Product { get; set; } = null!;
    }
}
