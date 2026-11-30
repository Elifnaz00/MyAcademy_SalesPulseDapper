using Microsoft.AspNetCore.Mvc;
using SalesPulse.Business.Services.Abstract;
using SalesPulse.Business.Services.Concrete;
using SalesPulse.Web.Models;

namespace SalesPulse.Web.Controllers
{
    public class SalesAnalysisController : Controller
    {
        private readonly ISalesAnalysisService _salesAnalysisService;
        private readonly ICustomerAnalysisService _customerAnalysisService;

        public SalesAnalysisController(ISalesAnalysisService salesAnalysisService, ICustomerAnalysisService customerAnalysisService)
        {
            _salesAnalysisService = salesAnalysisService;
            _customerAnalysisService = customerAnalysisService;
        }

        public async Task<IActionResult> TopCustomers()
        {
            var values = await _salesAnalysisService.GetTopCustomersAsync();

            return View(values);
        }

        public async Task<IActionResult> SalesByCity()
        {
            var values = await _salesAnalysisService.GetSalesByCityAsync();

            return View(values);
        }

        public async Task<IActionResult> MonthlyCategoryPerformance()
        {
            var result = await _salesAnalysisService.GetMonthlyCategoryPerformanceAsync();

            var model = new MonthlyCategoryPerformanceViewModel
            {
                Performances = result.Performances,
                Summary = result.Summary
            };

            return View(model);
        }

        public async Task<IActionResult> TopRevenueProducts()
        {
            var result = await _salesAnalysisService.GetTopRevenueProductsAsync();

            var model = new TopRevenueProductsViewModel
            {
                Products = result.Products,
                Summary = result.Summary
            };

            return View(model);
        }

        public async Task<IActionResult> RepeatPurchase()
        {
            var result = await _customerAnalysisService.GetRepeatPurchaseAnalysisAsync();

            var model = new CustomerRepeatPurchaseViewModel
            {
                TotalCustomerCount = result.TotalCustomerCount,
                RepeatCustomerCount = result.RepeatCustomerCount,
                SingleOrderCustomerCount = result.SingleOrderCustomerCount,
                RepeatPurchaseRate = result.RepeatPurchaseRate
            };

            return View(model);
        }
    }
}
