using System;
using System.Collections.Generic;

namespace BillingERP.Lib.Dtos
{
    public class OrderDto
    {
        public int OrderID { get; set; }
        public string OrderNo { get; set; }
        public int CustomerID { get; set; }
        public string? CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string? PaymentMode { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Remarks { get; set; }
        public string Status { get; set; } = "Pending";
        public bool IsConverted { get; set; }
        public List<OrderItemDto> Items { get; set; } = new();
        public bool IsOnline { get; set; }
    }
}
