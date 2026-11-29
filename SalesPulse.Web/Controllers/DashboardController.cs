using Microsoft.AspNetCore.Mvc;
using SalesPulse.Business.Services.Abstract;
using SalesPulse.Web.Models;

namespace SalesPulse.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }


        public async Task<IActionResult> Index(
                DateTime? startDate,
                DateTime? endDate)
        {
            var summary = await _dashboardService.GetSummaryAsync(
                startDate,
                endDate
            );

            var monthlySales = await _dashboardService.GetMonthlySalesAsync(
                startDate,
                endDate
            );

            var topCategories = await _dashboardService.GetTopCategoriesAsync(
            startDate,
            endDate
            );

            var topCities = await _dashboardService.GetTopCitiesAsync(
                startDate,
                endDate
            );

            var orderStatuses = await _dashboardService.GetOrderStatusesAsync(
            startDate,
            endDate
            );

            var topProducts = await _dashboardService.GetTopProductsAsync(
            startDate,
            endDate
        );


            var model = new DashboardViewModel
            {
                Summary = summary,
                MonthlySales = monthlySales,
                TopCategories = topCategories,
                TopCities = topCities,
                OrderStatuses = orderStatuses,
                TopProducts = topProducts
            };

            return View(model);
        }
    }
}
