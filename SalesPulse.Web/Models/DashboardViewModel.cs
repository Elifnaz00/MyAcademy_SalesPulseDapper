using SalesPulse.Entities.Dtos.Dashboard;

namespace SalesPulse.Web.Models
{
    public class DashboardViewModel
    {
        public DashboardSummaryDto Summary { get; set; }

        public List<MonthlySalesDto> MonthlySales { get; set; }

        public List<TopCategoryDto> TopCategories { get; set; }
        public List<TopCityDto> TopCities { get; set; }

        public List<OrderStatusDto> OrderStatuses { get; set; }
        public List<TopProductDto> TopProducts { get; set; }
    }
}
