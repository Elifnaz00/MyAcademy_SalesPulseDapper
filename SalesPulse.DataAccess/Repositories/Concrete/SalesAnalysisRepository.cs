using Dapper;
using SalesPulse.DataAccess.Context;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.SalesAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.DataAccess.Repositories.Concrete
{
    public class SalesAnalysisRepository : ISalesAnalysisRepository
    {
        private readonly DapperContext _context;

        public SalesAnalysisRepository(DapperContext context)
        {
            _context = context;
        }
        public async Task<List<TopCustomerDto>> GetTopCustomersAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT TOP 20
            cu.Id AS CustomerId,
            cu.FirstName + ' ' + cu.LastName AS CustomerName,
            SUM(o.TotalAmount) AS TotalRevenue
        FROM Orders o
        INNER JOIN Customers cu ON cu.Id = o.CustomerId
        WHERE o.OrderStatus NOT IN (6, 7)
        GROUP BY cu.Id, cu.FirstName, cu.LastName
        ORDER BY SUM(o.TotalAmount) DESC";

            var values = await connection.QueryAsync<TopCustomerDto>(query);

            return values.ToList();
        }


        public async Task<List<SalesByCityDto>> GetSalesByCityAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT
            c.Name AS CityName,
            SUM(o.TotalAmount) AS TotalRevenue
        FROM Orders o
        INNER JOIN Customers cu ON cu.Id = o.CustomerId
        INNER JOIN Cities c ON c.Id = cu.CityId
        WHERE o.OrderStatus NOT IN (6, 7)
        GROUP BY c.Id, c.Name
        ORDER BY SUM(o.TotalAmount) DESC";

            var values = await connection.QueryAsync<SalesByCityDto>(query);

            return values.ToList();
        }
    }
}
