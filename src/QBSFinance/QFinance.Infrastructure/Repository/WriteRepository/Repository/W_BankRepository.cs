using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_BankRepository : W_BaseRepository<BankEntity>, IW_BankRepository
    {
        public W_BankRepository(WriteDBContext context) : base(context)
        {
        }        
    }
}