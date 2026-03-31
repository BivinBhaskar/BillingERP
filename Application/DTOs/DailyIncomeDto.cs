using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BillingERP.Application.DTOs
{
    public class DailyIncomeDto
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
