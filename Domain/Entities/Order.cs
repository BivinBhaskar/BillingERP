using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Domain.Entities
{
    public class Order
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
        public List<OrderItem> Items { get; set; } = new();
        public bool IsOnline { get; set; }

        public Customer Customer { get; set; } = null!;
    }
}
