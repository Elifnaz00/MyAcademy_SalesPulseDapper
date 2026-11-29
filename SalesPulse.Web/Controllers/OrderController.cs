using Microsoft.AspNetCore.Mvc;
using SalesPulse.Business.Services.Abstract;
using SalesPulse.Entities.Dtos.Orders;
using SalesPulse.Web.Models;
using System.Text;
namespace SalesPulse.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IActionResult> Index(
            OrderFilterDto filter)
        {
            var orders = await _orderService.GetOrdersAsync(filter);

            var cities = await _orderService.GetCitiesAsync();

            var model = new OrderExplorerViewModel
            {
                Filter = filter,
                Orders = orders,
                Cities = cities
            };

            return View(model);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var order = await _orderService.GetOrderDetailAsync(id);

            if (order == null)
                return NotFound();

            return View(order);
        }


        [HttpGet]
        public async Task<IActionResult> Export(OrderFilterDto filter)
        {
            var orders = await _orderService.ExportOrdersAsync(filter);

            var csv = new StringBuilder();

            csv.AppendLine("Sipariş Numarası;Müşteri;Şehir;Sipariş Tarihi;Tutar;Durum");

            foreach (var order in orders)
            {
                var status = order.OrderStatus switch
                {
                    1 => "Beklemede",
                    2 => "Onaylandı",
                    3 => "Hazırlanıyor",
                    4 => "Kargoda",
                    5 => "Teslim Edildi",
                    6 => "İptal Edildi",
                    7 => "İade Edildi",
                    _ => "Bilinmiyor"
                };

                csv.AppendLine(string.Join(";",
                    CsvEscape(order.OrderNumber),
                    CsvEscape(order.CustomerName),
                    CsvEscape(order.CityName),
                    order.OrderDate.ToString("dd.MM.yyyy HH:mm"),
                    order.TotalAmount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                    CsvEscape(status)
                ));
            }

            var encoding = new UTF8Encoding(true);
            var bytes = encoding.GetBytes(csv.ToString());

            return File(
                bytes,
                "text/csv; charset=utf-8",
                $"SalesPulse_Siparisler_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            );
        }

        private static string CsvEscape(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            value = value.Replace("\"", "\"\"");

            return $"\"{value}\"";
        }
    }
}
