using SalesPulse.Entities.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Business.Services.Abstract
{
    public interface IOrderService
    {
        Task<PagedResultDto<OrderListDto>> GetOrdersAsync(
            OrderFilterDto filter);

        Task<OrderDetailDto> GetOrderDetailAsync(int id);

        Task<List<CityOptionDto>> GetCitiesAsync();

        Task<List<OrderListDto>> ExportOrdersAsync(OrderFilterDto filter);
    }
}
