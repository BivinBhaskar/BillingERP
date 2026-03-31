using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace BillingERP.Application.DTOs
{
    public class VendorDto
    {
        public long VendorID { get; set; }
        [Required, MaxLength(50)]
        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }
        [DisplayName("Contact Person")]
        public string? ContactPerson { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [MaxLength(10)]
        public string? Phone { get; set; }
        public string? GSTNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool Status { get; set; }
        [DisplayName("Vendor Type")]
        public string? VendorType { get; set; }
        public decimal BalanceAmount { get; set; }
    }
}
