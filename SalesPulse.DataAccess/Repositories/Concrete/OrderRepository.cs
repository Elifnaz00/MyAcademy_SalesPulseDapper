using Dapper;
using SalesPulse.DataAccess.Context;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.DataAccess.Repositories.Concrete
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DapperContext _context;

        public OrderRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<PagedResultDto<OrderListDto>> GetOrdersAsync(
            OrderFilterDto filter)
        {
            using (var connection = _context.CreateConnection())
            {
                var whereQuery = @"
                    WHERE
                        (@SearchTerm IS NULL
                            OR o.OrderNumber LIKE '%' + @SearchTerm + '%'
                            OR cu.FirstName + ' ' + cu.LastName LIKE '%' + @SearchTerm + '%'
                            OR cu.Email LIKE '%' + @SearchTerm + '%')
                        AND (@StartDate IS NULL OR o.OrderDate >= @StartDate)
                        AND (@EndDate IS NULL OR o.OrderDate < DATEADD(DAY, 1, @EndDate))
                        AND (@CityId IS NULL OR cu.CityId = @CityId)
                        AND (@OrderStatus IS NULL OR o.OrderStatus = @OrderStatus)
                        AND (@MinAmount IS NULL OR o.TotalAmount >= @MinAmount)
                        AND (@MaxAmount IS NULL OR o.TotalAmount <= @MaxAmount)
                ";

                var sortColumn = filter.SortBy switch
                {
                    "OrderDate" => "o.OrderDate",
                    "TotalAmount" => "o.TotalAmount",
                    "OrderNumber" => "o.OrderNumber",
                    _ => "o.OrderDate"
                };

                var sortDirection =
                    filter.SortDirection?.ToUpper() == "ASC"
                    ? "ASC"
                    : "DESC";

                var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
                var pageSize = filter.PageSize switch
                {
                    10 => 10,
                    20 => 20,
                    50 => 50,
                    _ => 10
                };

                var sql = $@"
                    SELECT COUNT(*)
                    FROM Orders o
                    INNER JOIN Customers cu ON o.CustomerId = cu.Id
                    {whereQuery};

                    SELECT
                        o.Id,
                        o.OrderNumber,
                        cu.FirstName + ' ' + cu.LastName AS CustomerName,
                        ci.Name AS CityName,
                        o.OrderDate,
                        o.TotalAmount,
                        o.OrderStatus
                    FROM Orders o
                    INNER JOIN Customers cu ON o.CustomerId = cu.Id
                    INNER JOIN Cities ci ON cu.CityId = ci.Id
                    {whereQuery}
                    ORDER BY {sortColumn} {sortDirection}
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY;
                ";

                var parameters = new
                {
                    filter.SearchTerm,
                    filter.StartDate,
                    filter.EndDate,
                    filter.CityId,
                    filter.OrderStatus,
                    filter.MinAmount,
                    filter.MaxAmount,
                    Offset = (pageNumber - 1) * pageSize,
                    PageSize = pageSize
                };

                using (var result = await connection.QueryMultipleAsync(
                    sql, parameters))
                {
                    var totalCount = await result.ReadSingleAsync<int>();
                    var orders = (await result.ReadAsync<OrderListDto>()).ToList();

                    return new PagedResultDto<OrderListDto>
                    {
                        Items = orders,
                        TotalCount = totalCount,
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalPages = (int)System.Math.Ceiling(
                            (double)totalCount / pageSize)
                    };
                }
            }
        }


        public async Task<OrderDetailDto> GetOrderDetailAsync(int id)
        {
            using (var connection = _context.CreateConnection())
            {
                var orderQuery = @"
            SELECT
                o.Id,
                o.OrderNumber,
                o.OrderDate,
                o.TotalAmount,
                o.OrderStatus,
                cu.FirstName + ' ' + cu.LastName AS CustomerName,
                cu.Email,
                cu.Phone,
                ci.Name AS CityName,
                p.PaymentMethod,
                p.PaymentStatus
            FROM Orders o
            INNER JOIN Customers cu ON o.CustomerId = cu.Id
            INNER JOIN Cities ci ON cu.CityId = ci.Id
            LEFT JOIN Payments p ON o.Id = p.OrderId
            WHERE o.Id = @Id;
        ";

                var order = await connection.QuerySingleOrDefaultAsync<OrderDetailDto>(
                    orderQuery,
                    new { Id = id });

                if (order == null)
                    return null;

                var productQuery = @"
            SELECT
                p.Name AS ProductName,
                od.Quantity,
                od.UnitPrice,
                od.LineTotal
            FROM OrderDetails od
            INNER JOIN Products p ON od.ProductId = p.Id
            WHERE od.OrderId = @OrderId;
        ";

                var products = await connection.QueryAsync<OrderProductDetailDto>(
                    productQuery,
                    new { OrderId = id });

                order.Products = products.ToList();

                return order;
            }
        }

        public async Task<List<CityOptionDto>> GetCitiesAsync()
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT
            Id,
            Name
        FROM Cities
        ORDER BY Name;
    ";

            var cities = await connection.QueryAsync<CityOptionDto>(query);

            return cities.ToList();
        }


        public async Task<List<OrderListDto>> ExportOrdersAsync(OrderFilterDto filter)
        {
            using var connection = _context.CreateConnection();

            var query = @"
        SELECT TOP 10000
            o.Id,
            o.OrderNumber,
            cu.FirstName + ' ' + cu.LastName AS CustomerName,
            ci.Name AS CityName,
            o.OrderDate,
            o.TotalAmount,
            o.OrderStatus
        FROM Orders o
        INNER JOIN Customers cu ON o.CustomerId = cu.Id
        INNER JOIN Cities ci ON cu.CityId = ci.Id
        WHERE
            (@SearchTerm IS NULL OR
             o.OrderNumber LIKE '%' + @SearchTerm + '%' OR
             cu.FirstName + ' ' + cu.LastName LIKE '%' + @SearchTerm + '%' OR
             cu.Email LIKE '%' + @SearchTerm + '%')

            AND (@StartDate IS NULL OR o.OrderDate >= @StartDate)
            AND (@EndDate IS NULL OR o.OrderDate < DATEADD(DAY, 1, @EndDate))
            AND (@CityId IS NULL OR cu.CityId = @CityId)
            AND (@OrderStatus IS NULL OR o.OrderStatus = @OrderStatus)
            AND (@MinAmount IS NULL OR o.TotalAmount >= @MinAmount)
            AND (@MaxAmount IS NULL OR o.TotalAmount <= @MaxAmount)

        ORDER BY o.OrderDate DESC, o.Id DESC;
    ";

            var parameters = new
            {
                SearchTerm = string.IsNullOrWhiteSpace(filter.SearchTerm)
                    ? null : filter.SearchTerm,

                StartDate = filter.StartDate,
                EndDate = filter.EndDate,
                CityId = filter.CityId,
                OrderStatus = filter.OrderStatus,
                MinAmount = filter.MinAmount,
                MaxAmount = filter.MaxAmount
            };

            var orders = await connection.QueryAsync<OrderListDto>(
                query,
                parameters
            );

            return orders.ToList();
        }
    }
}
