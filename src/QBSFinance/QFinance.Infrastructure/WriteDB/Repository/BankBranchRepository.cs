using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.WriteDB.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_BankBranchRepository : W_BaseRepository<BankBranchEntity>, IW_BankBranchRepository
    {
        public W_BankBranchRepository(WriteDBContext context) : base(context)
        {
        }


    }
}
