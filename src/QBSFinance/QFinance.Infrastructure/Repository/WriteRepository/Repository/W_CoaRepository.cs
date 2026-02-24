using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.WriteDB.IRepository;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_CoaRepository : W_BaseRepository<CoaEntity>, IW_CoaRepository
    {
        public W_CoaRepository(WriteDBContext context) : base(context)
        {
        }

        
    }
}