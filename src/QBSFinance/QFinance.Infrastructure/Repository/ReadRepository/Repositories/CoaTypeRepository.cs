using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class CoaTypeRepository : BaseRepository<CoaTypeEntity>, ICoaTypeRepository
    {
        public CoaTypeRepository(ReadDbContext context) : base(context)
        {
        }

        
    }
}