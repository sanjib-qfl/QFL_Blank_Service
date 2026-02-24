using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.ReadDB.IRepositories
{
    public interface IBatchRepository : IBaseRepository <BatchEntity>
    {
    }
}
