using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_VoucherTypeRepository : W_BaseRepository<VoucherTypeEntity>, IW_VoucherTypeRepository
    {
        public W_VoucherTypeRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
