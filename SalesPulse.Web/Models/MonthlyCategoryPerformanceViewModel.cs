using SalesPulse.Entities.Dtos.SalesAnalysis;

namespace SalesPulse.Web.Models
{
    public class MonthlyCategoryPerformanceViewModel
    {
        public List<MonthlyCategoryPerformanceDto> Performances { get; set; }

        public MonthlyCategorySummaryDto Summary { get; set; }
    }
}
