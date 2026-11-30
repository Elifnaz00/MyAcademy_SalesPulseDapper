using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.SalesAnalysis
{
    public class SalesByCityDto
    {
        public string CityName { get; set; }
        public decimal TotalRevenue { get; set; } //toplam gelir
    }
}
