using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.ReadDB.IRepositories
{
    public interface IApplicationMessageRepository : IBaseRepository<ApplicationMessageTemplete>
    {
    }
}
