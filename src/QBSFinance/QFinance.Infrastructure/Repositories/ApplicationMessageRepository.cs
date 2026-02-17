using QFinance.Domain.Entities;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repositories
{
    public class ApplicationMessageRepository : BaseRepository<ApplicationMessageTemplete>, IApplicationMessageRepository
    {
        public ApplicationMessageRepository(ReadDbContext context) : base(context)
        {
        }
    }
}
