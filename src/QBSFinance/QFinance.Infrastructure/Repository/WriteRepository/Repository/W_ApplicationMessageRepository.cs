using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_ApplicationMessageRepository : W_BaseRepository<ApplicationMessageTemplete>, IW_ApplicationMessageRepository
    {
        public W_ApplicationMessageRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
