using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Domain.Entities
{
    [Table("Payment")]
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public int? InvoiceID { get; set; }
        public int? CustomerID { get; set; }
        public long? SupplierID { get; set; } // bigint in DB

        [Required]
        public decimal Amount { get; set; }

        [Required, MaxLength(50)]
        public string PaymentMode { get; set; } = "Cash";

        [MaxLength(100)]
        public string? ReferenceNo { get; set; }

        [MaxLength(250)]
        public string? Notes { get; set; }

        public bool IsCustomerPayment { get; set; } = true;

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsPostedToAccounts { get; set; }

        // Navigation properties
        public virtual Customer? Customer { get; set; }
        public virtual Vendor? Supplier { get; set; }
        public virtual Invoice? Invoice { get; set; }
    }
}
