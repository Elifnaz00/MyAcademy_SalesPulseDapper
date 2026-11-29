using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.Orders
{
    public class PagedResultDto<T>
    {
        public List<T> Items { get; set; } //O sayfada gösterilecek siparişler

        public int TotalCount { get; set; } //Filtreye uyan toplam sipariş sayısı

        public int PageNumber { get; set; } //Mevcut sayfa

        public int PageSize { get; set; } //Sayfa başına kayıt sayısı

        public int TotalPages { get; set; } //Toplam sayfa sayısı
    }
}
