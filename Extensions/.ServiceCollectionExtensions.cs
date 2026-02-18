using EmployeeAPI.Business;
using EmployeeAPI.Data;
using Webapi_CoreApis.Interfaces;
using Webapi_CoreApis.Services;

namespace EmployeeAPI.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<CommonBusiness>();
            services.AddScoped<CommonDataLayer>();

            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICustomerService, CustomerService>();

            // ✅ Country Service Registration
            services.AddScoped<ICountryServices, CountryService>();

            return services;
        }
    }
}
