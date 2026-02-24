using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.WriteDB;
using QFinance.Infrastructure.Repository.WriteRepository.IRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.WriteRepository.Repository
{
    public class W_VoucherRepository : W_BaseRepository<VoucherEntity>, IW_VoucherRepository
    {
        public W_VoucherRepository(WriteDBContext context) : base(context)
        {
        }
    }
}
