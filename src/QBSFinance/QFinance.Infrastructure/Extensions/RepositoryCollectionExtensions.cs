using Microsoft.Extensions.DependencyInjection;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.ReadDB.Repositories;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using QFinance.Infrastructure.Repository.ReadRepository.Repositories;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using QFinance.Infrastructure.Repository.WriteRepository.Repository;
using QFinance.Infrastructure.WriteDB.IRepository;
using QFinance.Infrastructure.WriteDB.Repository;

namespace QFinance.Infrastructure.Extensions
{
    public static class RepositoryCollectionExtensions
    {
        public static void AddRepositoryDependencyInjection(this IServiceCollection service)
        {
            //Read Repository
            service.AddScoped<ICoaRepository, CoaRepository>();
            service.AddScoped<ICoaTypeRepository, CoaTypeRepository>();
            service.AddScoped<IBankRepository, BankRepository>();
            service.AddScoped<IBankBranchRepository, BankBranchRepository>();
            service.AddScoped<IBankAccountRepository, BankAccountRepository>();

            service.AddScoped<IBatchRepository, BatchRepository>();

            service.AddScoped<IFinancialYearRepository, FinancialYearRepository>();
            service.AddScoped<IFinancialYearDetailRepository, FinancialYearDetailRepository>();
            service.AddScoped<IVoucherTypeRepository, VoucherTypeRepository>();
            service.AddScoped<IVoucherRepository, VoucherRepository>();
            service.AddScoped<IVoucherDetailRepository, VoucherDetailRepository>();


            service.AddScoped<IApplicationMessageRepository, ApplicationMessageRepository>();


            //Write Repository
            service.AddScoped<IW_CoaRepository, W_CoaRepository>();
            service.AddScoped<IW_CoaTypeRepository, W_CoaTypeRepository>();
            service.AddScoped<IW_BankRepository, W_BankRepository>();
            service.AddScoped<IW_BankBranchRepository, W_BankBranchRepository>();
            service.AddScoped<IW_BankAccountRepository, W_BankAccountRepository>();

            service.AddScoped<IW_BatchRepository, W_BatchRepository>();

            service.AddScoped<IW_FinancialYearRepository, W_FinancialYearRepository>();
            service.AddScoped<IW_FinancialYearDetailRepository, W_FinancialYearDetailRepository>();
            service.AddScoped<IW_VoucherTypeRepository, W_VoucherTypeRepository>();
            service.AddScoped<IW_VoucherRepository, W_VoucherRepository>();
            service.AddScoped<IW_VoucherDetailRepository, W_VoucherDetailRepository>();


            service.AddScoped<IW_ApplicationMessageRepository, W_ApplicationMessageRepository>();
        }

    }
}
