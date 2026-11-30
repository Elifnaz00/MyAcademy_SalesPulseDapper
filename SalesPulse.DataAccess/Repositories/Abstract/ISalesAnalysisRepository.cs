using SalesPulse.Entities.Dtos.SalesAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.DataAccess.Repositories.Abstract
{
    public interface ISalesAnalysisRepository
    {
        Task<List<TopCustomerDto>> GetTopCustomersAsync();

        Task<List<SalesByCityDto>> GetSalesByCityAsync();
    }
}
