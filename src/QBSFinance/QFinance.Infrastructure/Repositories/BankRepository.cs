using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.IRepositories;
using QFinance.Infrastructure.Repositories;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QFinance.Infrastructure.Repositories
{
    public class BankRepository : BaseRepository<BankEntity>, IBankRepository
    {
        public BankRepository(ReadDbContext context) : base(context)
        {
        }

        
    }
}