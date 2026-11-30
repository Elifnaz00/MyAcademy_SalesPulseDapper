using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.SalesAnalysis
{
    public class MonthlyCategoryPerformanceResultDto
    {
        public List<MonthlyCategoryPerformanceDto> Performances { get; set; }

        public MonthlyCategorySummaryDto Summary { get; set; }
    }
}
