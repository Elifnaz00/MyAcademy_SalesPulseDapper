using SalesPulse.Business.Services.Abstract;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.Entities.Dtos.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Business.Services.Concrete
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<PagedResultDto<OrderListDto>> GetOrdersAsync(
            OrderFilterDto filter)
        {
            return await _orderRepository.GetOrdersAsync(filter);
        }

        public async Task<OrderDetailDto> GetOrderDetailAsync(int id)
        {
            return await _orderRepository.GetOrderDetailAsync(id);
        }

        public async Task<List<CityOptionDto>> GetCitiesAsync()
        {
            return await _orderRepository.GetCitiesAsync();
        }

        public async Task<List<OrderListDto>> ExportOrdersAsync(OrderFilterDto filter)
        {
            return await _orderRepository.ExportOrdersAsync(filter);
        }
    }
}
