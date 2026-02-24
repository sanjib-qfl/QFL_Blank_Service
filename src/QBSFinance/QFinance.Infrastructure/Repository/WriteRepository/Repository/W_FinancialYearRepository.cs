using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_FinancialYearRepository : W_BaseRepository<FinancialYearEntity>, IW_FinancialYearRepository
    {
        public W_FinancialYearRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
