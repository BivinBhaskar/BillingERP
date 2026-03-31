using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.DTOs
{
    public class PaymentDto
    {
        public int PaymentID { get; set; }
        public DateTime PaymentDate { get; set; }
        public int? InvoiceID { get; set; }
        public int? CustomerID { get; set; }
        public long? SupplierID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMode { get; set; } = "";
        public string? ReferenceNo { get; set; }
        public string? Notes { get; set; }
        public bool IsCustomerPayment { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        // Optional: for displaying related info
        public string? CustomerName { get; set; }
        public string? SupplierName { get; set; }
        public string? InvoiceNo { get; set; }
    }
}
