using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Mvc;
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
            service.AddScoped<ICoaService, CoaService>();
            service.AddScoped<ICoaTypeService, CoaTypeService>();
            service.AddScoped<IBankService, BankService>();
            service.AddScoped<IBankBranchService, BankBranchService>();
            service.AddScoped<IBankAccountService, BankAccountService>();
            service.AddScoped<IFinancialYearService, FinancialYearService>();
            service.AddScoped<IFinancialYearDetailService, FinancialYearDetailService>();
            service.AddScoped<IVoucherTypeService, VoucherTypeService>();
            service.AddScoped<IVoucherService, VoucherService>();
            service.AddScoped<IVoucherDetailService, VoucherDetailService>();

            service.AddScoped<IReqAndResService, ReqAndResService>();
            service.AddScoped<IBatchService, BatchService>();
        }
    }
}
