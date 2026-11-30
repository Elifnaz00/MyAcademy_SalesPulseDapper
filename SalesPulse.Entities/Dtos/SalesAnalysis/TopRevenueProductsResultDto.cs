using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.SalesAnalysis
{
    public class TopRevenueProductsResultDto
    {
        public List<TopRevenueProductDto> Products { get; set; }
        public TopRevenueProductSummaryDto Summary { get; set; }
    }
}
