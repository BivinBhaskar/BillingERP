using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Domain.Enums;


namespace BillingERP.Application.DTOs
{
    public class StockDto
    {
        public int StockID { get; set; }
        public int? ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Quantity { get; set; }
        public decimal RetailPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public ProductSize Size { get; set; }

        public decimal Total { get; set; }
    }
}
