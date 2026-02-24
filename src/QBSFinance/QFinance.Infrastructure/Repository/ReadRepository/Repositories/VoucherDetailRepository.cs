using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class VoucherDetailRepository : BaseRepository<VoucherDetailsEntity>, IVoucherDetailRepository
    {
        private readonly ReadDbContext _context;
        public VoucherDetailRepository(ReadDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<VoucherDetailsEntity>> GetAllWithNevigationsAsync()
        {
            return _context.VoucherDetails
                .Include(vd => vd.Voucher)
                .Include(vd => vd.Coa)
                .ToListAsync();
        }

        public Task<VoucherDetailsEntity> GetByIdWithNevigationsAsync(long id)
        {
            return _context.VoucherDetails
                .Include(vd => vd.Voucher)
                .Include(vd => vd.Coa)
                .FirstOrDefaultAsync(vd => vd.Id == id);
        }
    }
}
