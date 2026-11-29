using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.Orders
{
    public class OrderFilterDto
    {
        public string SearchTerm { get; set; } //	Sipariş no veya müşteri araması

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int? CityId { get; set; }
        public int? OrderStatus { get; set; }

        public decimal? MinAmount { get; set; }
        public decimal? MaxAmount { get; set; }

        public string SortBy { get; set; } //	Hangi alana göre sıralanacağı
        public string SortDirection { get; set; } //Artan veya azalan sıralama

        public int PageNumber { get; set; } = 1; //Hangi sayfanın gösterileceği
        public int PageSize { get; set; } = 10;  //Sayfada kaç sipariş olacağı
    }
}
