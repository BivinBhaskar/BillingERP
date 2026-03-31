namespace BillingERP.Lib.Models
{
    public class Vendor
    {
        public long VendorID { get; set; }
        public string VendorName { get; set; }
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? GSTNumber { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool Status { get; set; }
        public string? VendorType { get; set; }       
        public decimal? BalanceAmount { get; set; }   

        //public ICollection<Expense> Expenses { get; set; }
    }
}
