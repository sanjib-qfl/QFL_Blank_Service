using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using QFinance.Domain.RequestModels.BankAccount;

namespace QFinance.Application
{
    public static class FluentApiServiceCollectionExtension
    {
        public static IServiceCollection AddFluentApiDependencyInjection(
            this IServiceCollection services)
        {
            // FluentValidation
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssemblyContaining<BankAccountAddRequestValidator>();

            
            return services;
        }
    }
}
