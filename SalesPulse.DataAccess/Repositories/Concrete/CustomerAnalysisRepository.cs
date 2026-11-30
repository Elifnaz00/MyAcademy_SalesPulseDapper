using Dapper;
using SalesPulse.DataAccess.Context;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.SalesAnalysis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.DataAccess.Repositories.Concrete
{
 
        public class CustomerAnalysisRepository : ICustomerAnalysisRepository
        {
        private readonly DapperContext _context;

        public CustomerAnalysisRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<CustomerRepeatPurchaseDto> GetRepeatPurchaseAnalysisAsync()
            {

            using var connection = _context.CreateConnection();
            var query = @"
            WITH CustomerOrderCounts AS
(
    SELECT
        CustomerId,
        COUNT(Id) AS OrderCount
    FROM Orders
    WHERE OrderStatus NOT IN (6, 7)
    GROUP BY CustomerId
)
SELECT
    COUNT(*) AS TotalCustomerCount,

    COUNT(CASE
        WHEN OrderCount > 1 THEN 1
    END) AS RepeatCustomerCount,

    COUNT(CASE
        WHEN OrderCount = 1 THEN 1
    END) AS SingleOrderCustomerCount,

    CAST(
        COUNT(CASE WHEN OrderCount > 1 THEN 1 END) * 100.0
        / NULLIF(COUNT(*), 0)
        AS DECIMAL(5,2)
    ) AS RepeatPurchaseRate

FROM CustomerOrderCounts;";

                return await connection.QueryFirstAsync<CustomerRepeatPurchaseDto>(query);
            }
        }
    }

