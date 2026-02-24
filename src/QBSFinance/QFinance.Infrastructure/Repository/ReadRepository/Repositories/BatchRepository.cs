using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.ReadDB.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.ReadDB.Repositories
{
    public class BatchRepository : BaseRepository<BatchEntity>, IBatchRepository
    {
        public BatchRepository(ReadDbContext context) : base(context)
        {
        }
    }
}
