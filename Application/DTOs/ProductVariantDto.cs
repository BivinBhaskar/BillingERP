using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Domain.Enums;


namespace BillingERP.Application.DTOs
{
    public class ProductVariantDto
    {
        [Required]
        public ProductSize Size { get; set; }

        [Range(0, int.MaxValue)]
        public decimal Quantity { get; set; }
    }
}
