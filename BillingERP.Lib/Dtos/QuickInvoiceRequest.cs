using System;
using System.Collections.Generic;

namespace BillingERP.Lib.Dtos
{
    /// <summary>
    /// Used to receive data for creating a quick invoice (order + invoice).
    /// </summary>
    public class QuickInvoiceRequest
    {
        public int CustomerID { get; set; }
        public string? PaymentMode { get; set; }
        public string? Remarks { get; set; }
        public DateTime? OrderDate { get; set; }

        // List of items in this quick invoice
        //public List<QuickInvoiceItem> Items { get; set; } = new();
    }

    /// <summary>
    /// Represents a single item in a quick invoice.
    /// </summary>
    //public class QuickInvoiceItem
    //{
    //    public int ProductID { get; set; }
    //    public int Quantity { get; set; }
    //    public decimal UnitPrice { get; set; }
    //    public decimal Discount { get; set; }
    //    public decimal Tax { get; set; }
    //    public 
    //    public decimal Total { get; set; }
    //}
}
