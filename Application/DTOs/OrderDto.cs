//using BillingERP.Domain.Entities;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace BillingERP.Application.DTOs
//{ 
//    [Table("Order")]
//    public class OrderDto
//    {
//        [Key]
//        public int OrderID { get; set; }

//        [MaxLength(50)]
//        public string? OrderNo { get; set; }

//        [ForeignKey("Customer")]
//        public int CustomerID { get; set; }

//        [MaxLength(50)]
//        public string? PaymentMode { get; set; }

//        [Column(TypeName = "decimal(18,2)")]
//        public decimal TotalAmount { get; set; }

//        [MaxLength(20)]
//        public string? Status { get; set; } = "Pending";

//        [MaxLength(200)]
//        public string? Remarks { get; set; }

//        public bool IsConverted { get; set; } = false;

//        public DateTime OrderDate { get; set; } = DateTime.Now;
//        public DateTime CreatedDate { get; set; } = DateTime.Now;

//        public bool IsOnline { get; set; }
//        public virtual Customer? Customer { get; set; }
//        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
//    }
//}

using BillingERP.Domain.Entities;

namespace BillingERP.Application.DTOs
{
    public class OrderDto
    {
        public int OrderID { get; set; }
        public string? OrderNo { get; set; }
        public int CustomerID { get; set; }
        public string? PaymentMode { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; } = "Pending";
        public string? Remarks { get; set; }
        public bool IsConverted { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsOnline { get; set; }

        public CustomerDto? Customer { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}