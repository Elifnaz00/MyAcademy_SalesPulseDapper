using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Entities.Dtos.Dashboard
{
    public class TopCategoryDto
    {
        public string CategoryName { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
