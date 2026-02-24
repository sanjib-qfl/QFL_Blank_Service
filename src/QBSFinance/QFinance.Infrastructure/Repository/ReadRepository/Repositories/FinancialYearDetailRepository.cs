using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class FinancialYearDetailRepository : BaseRepository<FinancialYearDetailEntity>, IFinancialYearDetailRepository
    {
        private readonly ReadDbContext _context;
        public FinancialYearDetailRepository(ReadDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<FinancialYearDetailEntity>> GetAllWithFinancialYearAsync()
        {
            return _context.FinancialYearDetails.Include(x => x.FinancialYear).ToListAsync();
        }

        public Task<FinancialYearDetailEntity> GetByIdWithFinancialYearAsync(long id)
        {
            return _context.FinancialYearDetails.Include(x => x.FinancialYear).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
