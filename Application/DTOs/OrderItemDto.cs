using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Domain.Enums;


namespace BillingERP.Application.DTOs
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
