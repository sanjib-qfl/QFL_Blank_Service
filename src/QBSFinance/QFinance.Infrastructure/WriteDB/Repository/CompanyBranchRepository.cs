using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.WriteDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_CompanyBranchRepository : W_BaseRepository<CompanyBranchEntity>, ICompanyBranchRepository
    {

        public W_CompanyBranchRepository(WriteDBContext context) : base(context)
        {
        }


    }
}
