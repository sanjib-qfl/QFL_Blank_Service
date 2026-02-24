using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.WriteDB.IRepository;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_BankRepository : W_BaseRepository<BankEntity>, IW_BankRepository
    {
        public W_BankRepository(WriteDBContext context) : base(context)
        {
        }

        
    }
}