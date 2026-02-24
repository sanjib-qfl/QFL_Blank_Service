using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.IRepositories
{
    public interface IBankAccountRepository : IBaseRepository<BankAccountEntity>
    {
        Task<List<BankAccountEntity>> GetAllWithBankBranchAsync();
        Task<BankAccountEntity> GetByIdWithBankBranchAsync(long id);
    }
}
