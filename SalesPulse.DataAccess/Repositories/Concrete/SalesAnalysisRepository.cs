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

        public async Task<List<MonthlyCategoryPerformanceDto>> GetMonthlyCategoryPerformanceAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT
            c.Name AS CategoryName,
            YEAR(o.OrderDate) AS [Year],
            MONTH(o.OrderDate) AS [Month],
            SUM(od.LineTotal) AS TotalRevenue
        FROM Orders o
        INNER JOIN OrderDetails od ON od.OrderId = o.Id
        INNER JOIN Products p ON p.Id = od.ProductId
        INNER JOIN Categories c ON c.Id = p.CategoryId
        WHERE o.OrderStatus NOT IN (6, 7)
        GROUP BY
            c.Id,
            c.Name,
            YEAR(o.OrderDate),
            MONTH(o.OrderDate)
        ORDER BY
            [Year],
            [Month],
            TotalRevenue DESC";

            var values = await connection.QueryAsync<MonthlyCategoryPerformanceDto>(query);

            return values.ToList();
        }

        public async Task<MonthlyCategorySummaryDto> GetMonthlyCategorySummaryAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT
            COUNT(DISTINCT c.Id) AS CategoryCount,
            COUNT(DISTINCT
                YEAR(o.OrderDate) * 100 + MONTH(o.OrderDate)
            ) AS MonthCount,
            SUM(od.LineTotal) AS TotalRevenue
        FROM Orders o
        INNER JOIN OrderDetails od ON od.OrderId = o.Id
        INNER JOIN Products p ON p.Id = od.ProductId
        INNER JOIN Categories c ON c.Id = p.CategoryId
        WHERE o.OrderStatus NOT IN (6, 7)";

            var value = await connection.QuerySingleAsync<MonthlyCategorySummaryDto>(query);

            return value;
        }

        public async Task<List<TopRevenueProductDto>> GetTopRevenueProductsAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT TOP 20
            p.Name AS ProductName,
            c.Name AS CategoryName,
            p.UnitPrice AS UnitPrice,
            SUM(od.Quantity) AS TotalQuantity,
            SUM(od.LineTotal) AS TotalRevenue
        FROM Orders o
        INNER JOIN OrderDetails od ON od.OrderId = o.Id
        INNER JOIN Products p ON p.Id = od.ProductId
        INNER JOIN Categories c ON c.Id = p.CategoryId
        WHERE o.OrderStatus NOT IN (6, 7)
        GROUP BY
            p.Id,
            p.Name,
            p.UnitPrice,
            c.Name
        ORDER BY SUM(od.LineTotal) DESC";

            var values = await connection.QueryAsync<TopRevenueProductDto>(query);

            return values.ToList();
        }


        public async Task<TopRevenueProductSummaryDto> GetTopRevenueProductsSummaryAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT
            COUNT(DISTINCT p.Id) AS ProductCount,
            SUM(od.Quantity) AS TotalQuantity,
            SUM(od.LineTotal) AS TotalRevenue
        FROM Orders o
        INNER JOIN OrderDetails od ON od.OrderId = o.Id
        INNER JOIN Products p ON p.Id = od.ProductId
        WHERE o.OrderStatus NOT IN (6, 7)";

            var value = await connection.QuerySingleAsync<TopRevenueProductSummaryDto>(query);

            return value;
        }
    }
}
