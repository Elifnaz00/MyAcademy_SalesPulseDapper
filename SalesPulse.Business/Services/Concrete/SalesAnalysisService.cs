using SalesPulse.Business.Services.Abstract;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.SalesAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Business.Services.Concrete
{
    public class SalesAnalysisService : ISalesAnalysisService
    {
        private readonly ISalesAnalysisRepository _salesAnalysisRepository;

        public SalesAnalysisService(ISalesAnalysisRepository salesAnalysisRepository)
        {
            _salesAnalysisRepository = salesAnalysisRepository;
        }

        public async Task<List<TopCustomerDto>> GetTopCustomersAsync()
        {
            return await _salesAnalysisRepository.GetTopCustomersAsync();
        }

        public async Task<List<SalesByCityDto>> GetSalesByCityAsync()
        {
            return await _salesAnalysisRepository.GetSalesByCityAsync();
        }

        public async Task<MonthlyCategoryPerformanceResultDto> GetMonthlyCategoryPerformanceAsync()
        {
            var performances = await _salesAnalysisRepository.GetMonthlyCategoryPerformanceAsync();

            var summary = await _salesAnalysisRepository.GetMonthlyCategorySummaryAsync();

            return new MonthlyCategoryPerformanceResultDto
            {
                Performances = performances,
                Summary = summary
            };
        }

       
        public async Task<TopRevenueProductsResultDto> GetTopRevenueProductsAsync()
        {
            var products = await _salesAnalysisRepository.GetTopRevenueProductsAsync();

            var summary = await _salesAnalysisRepository.GetTopRevenueProductsSummaryAsync();

            return new TopRevenueProductsResultDto
            {
                Products = products,
                Summary = summary
            };
        }


    }
}
