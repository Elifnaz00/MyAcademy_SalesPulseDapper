namespace SalesPulse.Web.Models
{
    public class CustomerRepeatPurchaseViewModel
    {
        public int TotalCustomerCount { get; set; }

        public int RepeatCustomerCount { get; set; }

        public int SingleOrderCustomerCount { get; set; }

        public decimal RepeatPurchaseRate { get; set; }
    }
}
