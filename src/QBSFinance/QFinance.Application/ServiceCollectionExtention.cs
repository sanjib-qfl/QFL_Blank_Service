using Microsoft.Extensions.DependencyInjection;
using QFinance.Application.Interfaces;
using QFinance.Application.RedisService;
using QFinance.Application.Services;

namespace QFinance.Application
{
    public static class ServiceCollectionExtention
    {
        public static void AddServiceDependencyInjection(this IServiceCollection service)
        {
            //Redis
            service.AddScoped<IRedisCasheService, RedisCacheService>();

            //App Service
            service.AddScoped<ICompanyService, CompanyService>();
            service.AddScoped<IReqAndResService, ReqAndResService>();



            
            

        }
    }
}
