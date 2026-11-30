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
    public class CustomerAnalysisService : ICustomerAnalysisService
    {
        private readonly ICustomerAnalysisRepository _customerAnalysisRepository;

        public CustomerAnalysisService(ICustomerAnalysisRepository customerAnalysisRepository)
        {
            _customerAnalysisRepository = customerAnalysisRepository;
        }

        public async Task<CustomerRepeatPurchaseDto> GetRepeatPurchaseAnalysisAsync()
        {
            return await _customerAnalysisRepository.GetRepeatPurchaseAnalysisAsync();
        }
    }
}
