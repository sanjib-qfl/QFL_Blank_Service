using Mapster;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.DTOs;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class BankBranchRepository : BaseRepository<BankBranchEntity>, IBankBranchRepository
    {
        private readonly ReadDbContext _context;

        public BankBranchRepository(ReadDbContext context) : base(context)
        {
            _context = context;

        }

        public async Task<IQueryable<BankBranchDto>> GetAllBranchWithFilterAndPagination(Expression<Func<BankBranchEntity, bool>> expression)
        {
            var result = expression != null ? _context.BankBranches.AsQueryable().Where(expression).Include(x => x.Bank).ProjectToType<BankBranchDto>().AsNoTracking() 
                : _context.BankBranches.AsQueryable().Include(x => x.Bank).ProjectToType<BankBranchDto>().AsNoTracking();
            return result;
        }


        public async Task<List<BankBranchEntity>> GetAllWithBankAsync()
        {
            return await _context.BankBranches
                .Include(x => x.Bank)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<BankBranchEntity> GetByIdWithBankAsync(long id)
        {
            return await _context.BankBranches
                .Include(x => x.Bank)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
