using BillingERP.Lib.Enums;

namespace BillingERP.Lib.Dtos
{
    public class StockDto
    {
        public int StockID { get; set; }
        public int? ProductID { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal Quantity { get; set; }
        public decimal RetailPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public ProductSize Size { get; set; }

        public decimal Total { get; set; }
    }
}
