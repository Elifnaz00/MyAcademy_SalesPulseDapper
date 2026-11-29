using SalesPulse.Entities.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.DataAccess.Repositories.Abstract
{
    public interface IOrderRepository
    {
        Task<PagedResultDto<OrderListDto>> GetOrdersAsync(
             OrderFilterDto filter);

        Task<OrderDetailDto> GetOrderDetailAsync(int id);

        Task<List<CityOptionDto>> GetCitiesAsync();

        Task<List<OrderListDto>> ExportOrdersAsync(OrderFilterDto filter);
    }
}
