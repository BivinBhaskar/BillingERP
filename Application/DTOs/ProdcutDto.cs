using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using BillingERP.Domain.Enums;

namespace BillingERP.Application.DTOs
{
    public class ProductDto
    {
        public int ProductID { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(500)]
        public string? Description { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        // Optional total quantity (can be auto-calculated)
        public int Quantity { get; set; }

        public DateTime? CreatedDate { get; set; }

        [Required]
        public ProductCategory Category { get; set; }

        [MaxLength(50)]
        public string? Color { get; set; }

        [Required]
        public GenderType Gender { get; set; }

        [MaxLength(100)]
        public string? Brand { get; set; }

        [MaxLength(100)]
        public string? SKU { get; set; }

        [Required]
        public Status Status { get; set; }

        public int? ReorderLevel { get; set; }

        [DisplayName("Purchase Price")]
        public decimal? PurchasePrice { get; set; }

        // 🔥 Multi-size support
        public List<ProductVariantDto> Variants { get; set; } = new();
    }
}
