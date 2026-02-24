using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.IRepositories
{
    public interface ICoaRepository : IBaseRepository<CoaEntity>
    {
        Task<List<CoaEntity>> GetAllWithNevigationsAsync();
        Task<CoaEntity> GetByIdWithNevigationsAsync(long id);
    }
}
