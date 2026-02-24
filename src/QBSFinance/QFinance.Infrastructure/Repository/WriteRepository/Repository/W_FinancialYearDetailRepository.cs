using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_FinancialYearDetailRepository : W_BaseRepository<FinancialYearDetailEntity>, IW_FinancialYearDetailRepository
    {
        public W_FinancialYearDetailRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
