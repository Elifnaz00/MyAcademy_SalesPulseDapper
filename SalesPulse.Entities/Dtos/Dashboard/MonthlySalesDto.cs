using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.Dashboard
{
    public class MonthlySalesDto
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public decimal TotalRevenue { get; set; }

        public int TotalOrders { get; set; }
    }
}
