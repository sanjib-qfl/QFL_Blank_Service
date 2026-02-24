using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.IRepositories
{
    public interface IVoucherRepository : IBaseRepository<VoucherEntity>
    {
        Task<List<VoucherEntity>> GetAllWithNevigationsAsync();
        Task<VoucherEntity> GetByIdWithNevigationsAsync(long id);
    }
}
