using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.ReadDB.IRepositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QFinance.Infrastructure.ReadDB.Repositories
{
    public class BankRepository : BaseRepository<BankEntity>, IBankRepository
    {
        public BankRepository(ReadDbContext context) : base(context)
        {
        }

        
    }
}