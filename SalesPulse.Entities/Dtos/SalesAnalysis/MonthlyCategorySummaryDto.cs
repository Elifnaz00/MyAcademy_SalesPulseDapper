using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.SalesAnalysis
{
    public class MonthlyCategorySummaryDto
    {
        public int CategoryCount { get; set; }
        public int MonthCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
