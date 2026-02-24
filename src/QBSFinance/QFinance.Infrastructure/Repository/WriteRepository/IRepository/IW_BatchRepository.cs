using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.IRepository
{
    public interface IW_BatchRepository : IW_BaseRepository<BatchEntity>
    {
    }
}
