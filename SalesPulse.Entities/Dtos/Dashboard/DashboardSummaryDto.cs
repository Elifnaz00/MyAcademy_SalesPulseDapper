using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalOrders { get; set; }

        public decimal TotalRevenue { get; set; } //toplam gelir

        public int TotalCustomers { get; set; }

        public decimal AverageBasketAmount { get; set; }
    }
}
