using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.WriteDB.IRepository;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_CoaTypeRepository : W_BaseRepository<CoaTypeEntity>, IW_CoaTypeRepository
    {
        public W_CoaTypeRepository(WriteDBContext context) : base(context)
        {
        }

        
    }
}