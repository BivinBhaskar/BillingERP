using System.ComponentModel.DataAnnotations;
using BillingERP.Lib.Enums;

namespace BillingERP.Lib.Dtos
{
    public class ProductVariantDto
    {
        [Required]
        public ProductSize Size { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }
    }
}
