using SalesPulse.Entities.Dtos.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.DataAccess.Repositories.Abstract
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetSummaryAsync(
           DateTime? startDate,
           DateTime? endDate);


        Task<List<MonthlySalesDto>> GetMonthlySalesAsync(
        DateTime? startDate,
        DateTime? endDate);

        Task<List<TopCategoryDto>> GetTopCategoriesAsync(
        DateTime? startDate,
        DateTime? endDate);

        Task<List<TopCityDto>> GetTopCitiesAsync(
        DateTime? startDate,
        DateTime? endDate);

        Task<List<OrderStatusDto>> GetOrderStatusesAsync(
            DateTime? startDate,
            DateTime? endDate);


        Task<List<TopProductDto>> GetTopProductsAsync(
            DateTime? startDate,
            DateTime? endDate);

    }
}
