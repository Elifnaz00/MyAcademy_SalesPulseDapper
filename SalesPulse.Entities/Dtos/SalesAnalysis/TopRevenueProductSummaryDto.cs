using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.SalesAnalysis
{
    public class TopRevenueProductSummaryDto
    {
        public int ProductCount { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
