using Microsoft.AspNetCore.Mvc;
using SalesPulse.Business.Services.Abstract;

namespace SalesPulse.Web.Controllers
{
    public class SalesAnalysisController : Controller
    {
        private readonly ISalesAnalysisService _salesAnalysisService;

        public SalesAnalysisController(ISalesAnalysisService salesAnalysisService)
        {
            _salesAnalysisService = salesAnalysisService;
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
    }
}
