using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Domain.Enums;


namespace BillingERP.Domain.Entities
{
    public class Stock
    {
        public int StockID { get; set; }
        public long ExpenseID { get; set; }
        public int? ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public ProductSize Size { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation
        public Expense? Expense { get; set; }
        public Product? Product { get; set; } // optional
    }
}
