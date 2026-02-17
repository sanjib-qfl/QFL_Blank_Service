using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.BaseRepository;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.ReadDB.IRepositories;
using QFinance.Infrastructure.WriteDB;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QFinance.Infrastructure.WriteDB.Repository
{
    public class W_BankRepository : W_BaseRepository<BankEntity>, IBankRepository
    {
        public W_BankRepository(WriteDBContext context) : base(context)
        {
        }

        
    }
}