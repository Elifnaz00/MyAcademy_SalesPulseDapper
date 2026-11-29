using SalesPulse.DataAccess.Context;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;



namespace SalesPulse.DataAccess.Repositories.Concrete
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly DapperContext _context;

        public DashboardRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync(
            DateTime? startDate,
            DateTime? endDate)
        {
            using (var connection = _context.CreateConnection())
            {
                var query = @"
                SELECT
                    COUNT(DISTINCT o.Id) AS TotalOrders,
                    SUM(o.TotalAmount) AS TotalRevenue,
                    COUNT(DISTINCT o.CustomerId) AS TotalCustomers,
                    AVG(o.TotalAmount) AS AverageBasketAmount
                FROM Orders o
                WHERE
                    (@StartDate IS NULL OR o.OrderDate >= @StartDate)
                    AND
                    (@EndDate IS NULL OR o.OrderDate < DATEADD(DAY, 1, @EndDate))
                    AND o.OrderStatus NOT IN (6, 7);
            ";

                var parameters = new
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await connection.QuerySingleAsync<DashboardSummaryDto>(
                    query,
                    parameters
                );

                return result;
            }

           
        }



        public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync(
            DateTime? startDate,
            DateTime? endDate)
        {
            using (var connection = _context.CreateConnection())
            {
                var query = @"
            SELECT
                YEAR(OrderDate) AS Year,
                MONTH(OrderDate) AS Month,
                SUM(TotalAmount) AS TotalRevenue,
                COUNT(*) AS TotalOrders
            FROM Orders
            WHERE
                (@StartDate IS NULL OR OrderDate >= @StartDate)
                AND
                (@EndDate IS NULL OR OrderDate < DATEADD(DAY, 1, @EndDate))
                AND OrderStatus NOT IN (6, 7)
            GROUP BY
                YEAR(OrderDate),
                MONTH(OrderDate)
            ORDER BY
                Year, Month;
        ";

                var parameters = new
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await connection.QueryAsync<MonthlySalesDto>(
                    query,
                    parameters
                );

                return result.ToList();
            }
        }


        public async Task<List<TopCategoryDto>> GetTopCategoriesAsync(
    DateTime? startDate,
    DateTime? endDate)
        {
            using (var connection = _context.CreateConnection())
            {
                var query = @"
            SELECT TOP 10
                c.Name AS CategoryName,
                SUM(od.LineTotal) AS TotalRevenue
            FROM Orders o
            INNER JOIN OrderDetails od ON o.Id = od.OrderId
            INNER JOIN Products p ON od.ProductId = p.Id
            INNER JOIN Categories c ON p.CategoryId = c.Id
            WHERE
                (@StartDate IS NULL OR o.OrderDate >= @StartDate)
                AND
                (@EndDate IS NULL OR o.OrderDate < DATEADD(DAY, 1, @EndDate))
                AND o.OrderStatus NOT IN (6, 7)
            GROUP BY c.Name
            ORDER BY TotalRevenue DESC;
        ";

                var parameters = new
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await connection.QueryAsync<TopCategoryDto>(
                    query,
                    parameters
                );

                return result.ToList();
            }
        }

        public async Task<List<TopCityDto>> GetTopCitiesAsync(
    DateTime? startDate,
    DateTime? endDate)
        {
            using (var connection = _context.CreateConnection())
            {
                var query = @"
            SELECT TOP 10
                c.Name AS CityName,
                SUM(o.TotalAmount) AS TotalRevenue,
                COUNT(o.Id) AS TotalOrders
            FROM Orders o
            INNER JOIN Customers cu ON o.CustomerId = cu.Id
            INNER JOIN Cities c ON cu.CityId = c.Id
            WHERE
                (@StartDate IS NULL OR o.OrderDate >= @StartDate)
                AND
                (@EndDate IS NULL OR o.OrderDate < DATEADD(DAY, 1, @EndDate))
                AND o.OrderStatus NOT IN (6, 7)
            GROUP BY c.Name
            ORDER BY TotalRevenue DESC;
        ";

                var parameters = new
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await connection.QueryAsync<TopCityDto>(
                    query,
                    parameters
                );

                return result.ToList();
            }
        }


        public async Task<List<OrderStatusDto>> GetOrderStatusesAsync(
            DateTime? startDate,
            DateTime? endDate)
        {
            using (var connection = _context.CreateConnection())
            {
                var query = @"
            SELECT
                OrderStatus,
                COUNT(*) AS TotalOrders
            FROM Orders
            WHERE
                (@StartDate IS NULL OR OrderDate >= @StartDate)
                AND
                (@EndDate IS NULL OR OrderDate < DATEADD(DAY, 1, @EndDate))
            GROUP BY OrderStatus
            ORDER BY OrderStatus;
        ";

                var parameters = new
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await connection.QueryAsync<OrderStatusDto>(
                    query,
                    parameters
                );

                return result.ToList();
            }
        }

        public async Task<List<TopProductDto>> GetTopProductsAsync(
            DateTime? startDate,
            DateTime? endDate)
        {
            using (var connection = _context.CreateConnection())
            {
                var query = @"
            SELECT TOP 10
                p.Name AS ProductName,
                SUM(od.Quantity) AS TotalQuantity,
                SUM(od.LineTotal) AS TotalRevenue
            FROM Orders o
            INNER JOIN OrderDetails od ON o.Id = od.OrderId
            INNER JOIN Products p ON od.ProductId = p.Id
            WHERE
                (@StartDate IS NULL OR o.OrderDate >= @StartDate)
                AND
                (@EndDate IS NULL OR o.OrderDate < DATEADD(DAY, 1, @EndDate))
                AND o.OrderStatus NOT IN (6, 7)
            GROUP BY p.Name
            ORDER BY TotalQuantity DESC;
        ";

                var parameters = new
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                var result = await connection.QueryAsync<TopProductDto>(
                    query,
                    parameters
                );

                return result.ToList();
            }
        }


    }
}
