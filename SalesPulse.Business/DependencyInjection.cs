using Microsoft.Extensions.DependencyInjection;
using SalesPulse.Business.Services.Abstract;
using SalesPulse.Business.Services.Concrete;
using SalesPulse.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesPulse.Business
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusiness(
           this IServiceCollection services)
        {
            services.AddDataAccess();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ISalesAnalysisService, SalesAnalysisService>();
            services.AddScoped<ICustomerAnalysisService, CustomerAnalysisService>();

            return services;
        }
    }
}
