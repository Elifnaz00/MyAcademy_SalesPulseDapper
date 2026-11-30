using Microsoft.Extensions.DependencyInjection;
using SalesPulse.DataAccess.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SalesPulse.DataAccess.Repositories.Abstract;
using SalesPulse.DataAccess.Repositories.Concrete;



namespace SalesPulse.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(
            this IServiceCollection services)
        {
            services.AddScoped<DapperContext>();
            services.AddScoped<IDashboardRepository, DashboardRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<ISalesAnalysisRepository, SalesAnalysisRepository>();
            services.AddScoped<ICustomerAnalysisRepository, CustomerAnalysisRepository>();



            return services;
        }
    }
}
