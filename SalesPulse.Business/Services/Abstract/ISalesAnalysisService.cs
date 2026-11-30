using SalesPulse.Entities.Dtos.SalesAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Business.Services.Abstract
{
    public interface ISalesAnalysisService
    {
        Task<List<TopCustomerDto>> GetTopCustomersAsync();

        Task<List<SalesByCityDto>> GetSalesByCityAsync();

        Task<MonthlyCategoryPerformanceResultDto> GetMonthlyCategoryPerformanceAsync();

        Task<TopRevenueProductsResultDto> GetTopRevenueProductsAsync();
    }
}
