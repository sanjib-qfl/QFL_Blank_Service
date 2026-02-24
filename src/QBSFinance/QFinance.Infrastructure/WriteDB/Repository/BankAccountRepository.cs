using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.WriteDB.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_BankAccountRepository : W_BaseRepository<BankAccountEntity>, IW_BankAccountRepository
    {
        public W_BankAccountRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
