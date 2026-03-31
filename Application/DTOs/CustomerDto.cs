using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BillingERP.Application.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        [Required, MaxLength(100)]
        [DisplayName("Customer Name")]
        public string CustomerName { get; set; } = null!;
        [MaxLength(10)]
        public string? Phone { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [MaxLength(500)]
        public string? Address { get; set; }
        [DisplayName("Amount Spent")]
        public decimal AmountSpent { get; set; } = 0.00M;
        [DisplayName("Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        [DisplayName("Status")]
        public bool IsActive { get; set; } = true;
    }

    //public class QuickCustomerRequest
    //{
    //    public string Phone { get; set; } = null!;
    //    public string CustomerName { get; set; } = null!;
    //    public string? Address { get; set; }
    //}
}
