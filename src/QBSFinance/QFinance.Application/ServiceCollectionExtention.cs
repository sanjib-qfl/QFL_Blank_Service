using Microsoft.Extensions.DependencyInjection;
using QFinance.Application.Interfaces;
using QFinance.Application.Services;

namespace QFinance.Application
{
    public static class ServiceCollectionExtention
    {
        public static void AddServiceDependencyInjection(this IServiceCollection service)
        {
            service.AddScoped<ICompanyService, CompanyService>();
            service.AddScoped<IReqAndResService, ReqAndResService>();
            

        }
    }
}
