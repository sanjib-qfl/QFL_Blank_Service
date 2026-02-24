using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class VoucherTypeRepository : BaseRepository<VoucherTypeEntity>, IVoucherTypeRepository
    {
        public VoucherTypeRepository(ReadDbContext context) : base(context)
        {
        }
    }
}
