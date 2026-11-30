using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.SalesAnalysis
{
    public class CustomerRepeatPurchaseDto
    {
        public int TotalCustomerCount { get; set; }

        public int RepeatCustomerCount { get; set; }

        public int SingleOrderCustomerCount { get; set; }

        public decimal RepeatPurchaseRate { get; set; }
    }
}
