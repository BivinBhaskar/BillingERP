namespace BillingERP.Application.DTOs
{
    public class ExpenseDto
    {
        public long ExpenseID { get; set; }
        public long VendorID { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }

        public string PaymentType { get; set; }
        public string PayerName { get; set; }
        public string PaymentStatus { get; set; }

        public bool IsActive { get; set; }

        // ✅ REQUIRED
        public bool IsPostedToAccounts { get; set; }

        public string? Comments { get; set; }
        public decimal? OtherExpenseAmount { get; set; }
        public string? OtherExpenseNote { get; set; }

        public string? VendorName { get; set; }

        public string? ItemsJson { get; set; }
        public List<StockDto>? Items { get; set; }
    }
}
