using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class BankAccountRepository : BaseRepository<BankAccountEntity>, IBankAccountRepository
    {
        private readonly ReadDbContext _context;
        public BankAccountRepository(ReadDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<BankAccountEntity>> GetAllWithBankBranchAsync()
        {
            return await _context.BankAccounts
                .Include(x => x.BankBranch)
                .Include(x => x.BankBranch.Bank)
                .Include(x => x.PaymentOrders)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<BankAccountEntity> GetByIdWithBankBranchAsync(long id)
        {
            return await _context.BankAccounts
                .Include(x => x.BankBranch)
                .Include(x => x.BankBranch.Bank)
                .Include(x => x.PaymentOrders)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
