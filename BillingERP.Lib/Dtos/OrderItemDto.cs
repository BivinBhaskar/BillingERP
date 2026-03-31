using BillingERP.Lib.Enums;
using System;

namespace BillingERP.Lib.Dtos
{
    public class OrderItemDto
    {
        public int ProductID { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // 🆕 Added fields for billing
        public decimal Discount { get; set; }
        public decimal Tax { get; set; }
        public ProductSize? Size { get; set; }


        public decimal Total { get; set; }
    }
}
