using SalesPulse.Business.Services.Abstract;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Business.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync(
            DateTime? startDate,
            DateTime? endDate)
        {
            return await _dashboardRepository.GetSummaryAsync(
                startDate,
                endDate
            );
        }


        public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync(
        DateTime? startDate,
        DateTime? endDate)
        {
            return await _dashboardRepository.GetMonthlySalesAsync(
                startDate,
                endDate
            );
        }


        public async Task<List<TopCategoryDto>> GetTopCategoriesAsync(
        DateTime? startDate,
        DateTime? endDate)
        {
            return await _dashboardRepository.GetTopCategoriesAsync(
                startDate,
                endDate
            );
        }

        public async Task<List<TopCityDto>> GetTopCitiesAsync(
        DateTime? startDate,
        DateTime? endDate)
        {
            return await _dashboardRepository.GetTopCitiesAsync(
                startDate,
                endDate
            );
        }


        public async Task<List<OrderStatusDto>> GetOrderStatusesAsync(
    DateTime? startDate,
    DateTime? endDate)
        {
            return await _dashboardRepository.GetOrderStatusesAsync(
                startDate,
                endDate
            );
        }

        public async Task<List<TopProductDto>> GetTopProductsAsync(
    DateTime? startDate,
    DateTime? endDate)
        {
            return await _dashboardRepository.GetTopProductsAsync(
                startDate,
                endDate
            );
        }
    }
}
