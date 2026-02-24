using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.WriteDB;
using QFinance.Infrastructure.WriteDB.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_CompanyBranchRepository : W_BaseRepository<CompanyBranchEntity>, IW_CompanyBranchRepository
    {

        public W_CompanyBranchRepository(WriteDBContext context) : base(context)
        {
        }


    }
}
