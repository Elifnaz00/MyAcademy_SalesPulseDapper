using SalesPulse.Entities.Dtos.SalesAnalysis;

namespace SalesPulse.Web.Models
{
    public class TopRevenueProductsViewModel
    {
        public List<TopRevenueProductDto> Products { get; set; }
        public TopRevenueProductSummaryDto Summary { get; set; }
    }
}
