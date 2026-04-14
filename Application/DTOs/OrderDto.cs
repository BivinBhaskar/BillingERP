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
        public string? CustomerName { get; set; }

        //public CustomerDto? Customer { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
    }
}