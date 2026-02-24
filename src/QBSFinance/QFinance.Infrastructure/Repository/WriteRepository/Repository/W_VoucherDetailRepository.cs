using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_VoucherDetailRepository : W_BaseRepository<VoucherDetailsEntity>, IW_VoucherDetailRepository
    {
        public W_VoucherDetailRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
