using QFinance.Domain.Entities;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repositories
{
    public class CompanyBranchRepository : BaseRepository<CompanyBranchEntity>, ICompanyBranchRepository
    {

        public CompanyBranchRepository(ReadDbContext context) : base(context)
        {
        }


    }
}
