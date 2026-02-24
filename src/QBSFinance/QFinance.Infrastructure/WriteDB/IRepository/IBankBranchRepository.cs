using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.IRepository
{
    public interface IW_BankBranchRepository :IW_BaseRepository<BankBranchEntity>
    {
    }
}
