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
    public class W_CompanyRepository : W_BaseRepository<CompanyEntity>, ICompanyRepository
    {

        public W_CompanyRepository(WriteDBContext context) : base(context)
        {
        }

        
    }
}