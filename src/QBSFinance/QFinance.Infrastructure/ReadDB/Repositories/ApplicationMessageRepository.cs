using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.ReadDB.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.ReadDB.Repositories
{
    public class ApplicationMessageRepository : BaseRepository<ApplicationMessageTemplete>, IApplicationMessageRepository
    {
        public ApplicationMessageRepository(ReadDbContext context) : base(context)
        {
        }
    }
}
