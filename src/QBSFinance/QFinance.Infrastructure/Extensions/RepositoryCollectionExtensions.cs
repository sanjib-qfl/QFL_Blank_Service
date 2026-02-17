using Microsoft.Extensions.DependencyInjection;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.ReadDB.Repositories;

namespace QFinance.Infrastructure.Extensions
{
    public static class RepositoryCollectionExtensions
    {
        public static void AddRepositoryDependencyInjection(this IServiceCollection service)
        {
            
            //service.AddScoped<IBaseRepository, BaseRepository>();
            service.AddScoped<IBankRepository, BankRepository>();
            service.AddScoped<ICompanyRepository, CompanyRepository>();
            service.AddScoped<ICompanyBranchRepository, CompanyBranchRepository>();
            service.AddScoped<IApplicationMessageRepository, ApplicationMessageRepository>();


            

        }

    }
}
