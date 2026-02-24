using Microsoft.Extensions.DependencyInjection;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using Mapster;
using System.Reflection;

namespace QFinance.Infrastructure.Mapping
{
    public static class MappingConfig 
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<BankBranchEntity, BankBranchDto>
                .NewConfig()
                .Map(dest => dest.BankName, src => src.Bank != null ? src.Bank.BankName : null);




            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());

        }
    }
}
