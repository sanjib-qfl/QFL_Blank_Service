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
    public class VoucherRepository : BaseRepository<VoucherEntity>, IVoucherRepository
    {
        private readonly ReadDbContext _context;
        public VoucherRepository(ReadDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<VoucherEntity>> GetAllWithNevigationsAsync()
        {
            return _context.Vouchers
                .Include(v => v.Batch)
                .Include(v => v.VoucherType)
                .Include(v => v.FinancialYearEntity)
                .ThenInclude(fy => fy.FinancialYearDetails)
                .ToListAsync();
        }

        public Task<VoucherEntity> GetByIdWithNevigationsAsync(long id)
        {
            return _context.Vouchers
                .Include(v => v.Batch)
                .Include(v => v.VoucherType)
                .Include(v => v.FinancialYearEntity)
                .ThenInclude(fy => fy.FinancialYearDetails)
                .FirstOrDefaultAsync(v => v.Id == id);
        }
    }
}
