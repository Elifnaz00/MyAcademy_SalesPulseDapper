using SalesPulse.Entities.Dtos.Orders;

namespace SalesPulse.Web.Models
{
    public class OrderExplorerViewModel
    {
        public OrderFilterDto Filter { get; set; } //Kullanıcının seçtiği filtreleri View'a gönderiyoruz.

        public PagedResultDto<OrderListDto> Orders { get; set; }

        public List<CityOptionDto> Cities { get; set; }
    }
}
