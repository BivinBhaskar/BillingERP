using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingERP.Application.DTOs;

namespace BillingERP.Application.Interfaces
{
    public interface IProductConversionService
    {
        Task<bool> CreateAsync(ProductConversionDto dto);
    }
}
