using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.IRepositories
{
    public interface IFinancialYearDetailRepository : IBaseRepository<FinancialYearDetailEntity>
    {
        Task<List<FinancialYearDetailEntity>> GetAllWithFinancialYearAsync();
        Task<FinancialYearDetailEntity> GetByIdWithFinancialYearAsync(long id);
    }
}
