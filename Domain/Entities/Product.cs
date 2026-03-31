using BillingERP.Domain.Enums;

namespace BillingERP.Domain.Entities
{
    public class Product
    {
        public int ProductID { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public decimal Price { get; set; }

        // Optional: can be auto-calculated from variants if needed
        //public int Quantity { get; set; }

        public DateTime? CreatedDate { get; set; }

        public ProductCategory Category { get; set; }
        public string? Color { get; set; }
        public GenderType Gender { get; set; }

        public string? Brand { get; set; }
        public string? SKU { get; set; }

        public Status Status { get; set; }

        public int? ReorderLevel { get; set; }
        public decimal? PurchasePrice { get; set; }

        // 🔥 One product → many size variants
        public List<ProductVariant> Variants { get; set; } = new();
    }
}
