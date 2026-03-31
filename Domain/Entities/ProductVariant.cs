using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Domain.Enums;


namespace BillingERP.Domain.Entities
{
    public class ProductVariant
    {
        public int ProductVariantId { get; set; }

        public ProductSize Size { get; set; }
        public decimal Quantity { get; set; }

        // Foreign Key
        public int ProductID { get; set; }

        // Navigation
        public Product Product { get; set; } = null!;
    }
}
