using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.IRepositories
{
    public interface IBankBranchRepository: IBaseRepository<BankBranchEntity>
    {
        Task<IQueryable<BankBranchDto>> GetAllBranchWithFilterAndPagination(Expression<Func<BankBranchEntity, bool>> expression);
        Task<List<BankBranchEntity>> GetAllWithBankAsync();
        Task<BankBranchEntity> GetByIdWithBankAsync(long id);
    }
}
