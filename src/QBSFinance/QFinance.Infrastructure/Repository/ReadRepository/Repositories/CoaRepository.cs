using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class CoaRepository : BaseRepository<CoaEntity>, ICoaRepository
    {
        private readonly ReadDbContext _context;
        public CoaRepository(ReadDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<CoaEntity>> GetAllWithNevigationsAsync()
        {
            return _context.Coas
                .Include(x => x.CoaType)
                .Include(x => x.Parent)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<CoaEntity> GetByIdWithNevigationsAsync(long id)
        {
            return _context.Coas
                .Include(x => x.CoaType)
                .Include(x => x.Parent)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}