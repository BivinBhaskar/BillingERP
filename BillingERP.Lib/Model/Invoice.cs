using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BillingERP.Lib.Models
{
    [Table("Invoice")]
    public class Invoice
    {
        [Key]
        public int InvoiceID { get; set; }

        [ForeignKey("Order")]
        public int OrderID { get; set; }

        [Required, MaxLength(100)]
        public string InvoiceNo { get; set; } = null!;

        public DateTime InvoiceDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        [MaxLength(50)]
        public string? PaymentMode { get; set; }

        [MaxLength(200)]
        public string? Remarks { get; set; }

        public virtual Order? Order { get; set; }
    }
}
