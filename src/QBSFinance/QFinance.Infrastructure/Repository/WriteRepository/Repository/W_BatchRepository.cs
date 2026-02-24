using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.WriteDB.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_BatchRepository : W_BaseRepository<BatchEntity>, IW_BatchRepository
    {
        public W_BatchRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
