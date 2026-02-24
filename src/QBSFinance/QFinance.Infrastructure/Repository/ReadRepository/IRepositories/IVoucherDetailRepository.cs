using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.IRepositories
{
    public interface IVoucherDetailRepository : IBaseRepository<VoucherDetailsEntity>
    {
        Task<List<VoucherDetailsEntity>> GetAllWithNevigationsAsync();
        Task<VoucherDetailsEntity> GetByIdWithNevigationsAsync(long id);
    }
}
