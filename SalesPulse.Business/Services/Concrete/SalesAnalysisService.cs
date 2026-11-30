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
    }
}
