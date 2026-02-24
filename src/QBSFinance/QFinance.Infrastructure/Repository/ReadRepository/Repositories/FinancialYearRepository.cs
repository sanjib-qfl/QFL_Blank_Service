using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class FinancialYearRepository : BaseRepository<FinancialYearEntity>, IFinancialYearRepository
    {
        public FinancialYearRepository(ReadDbContext context) : base(context)
        {
            
        }
    }
}
