using Mapster;
using QFinance.Api.Models.Company;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;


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
