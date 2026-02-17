using Mapster;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Domain.Models.Company;


namespace QFinance.Infrastructure.Mapping
{
    public class MappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CompanyEntity, CompanyDto>();
            config.NewConfig<CompanyAddRequestModel, CompanyEntity>();
        }
    }
}
