using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.DBContext.ReadDB;
using QFinance.Infrastructure.Repository.ReadRepository.IRepositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QFinance.Infrastructure.Repository.ReadRepository.Repositories
{
    public class BankRepository : BaseRepository<BankEntity>, IBankRepository
    {
        public BankRepository(ReadDbContext context) : base(context)
        {
        }

        
    }
}