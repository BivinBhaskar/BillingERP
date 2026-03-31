using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.DTOs
{
    public class InvoiceDto
    {
        public int InvoiceID { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal GrandTotal { get; set; }
        public string? PaymentMode { get; set; }
        public string? Remarks { get; set; }

        public int OrderID { get; set; }
        public string? CustomerName { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}
