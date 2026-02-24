using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_BankAccountRepository : W_BaseRepository<BankAccountEntity>, IW_BankAccountRepository
    {
        public W_BankAccountRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
