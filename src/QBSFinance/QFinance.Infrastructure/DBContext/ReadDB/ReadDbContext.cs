using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Bcpg;
using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;
using QFinance.Infrastructure.DBContext;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace QFinance.Infrastructure.DBContext.ReadDB
{
    public class ReadDbContext : BaseDbContext
    {
        public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options)
        {
        }

        public DbSet<BankEntity> Banks { get; set; }
        public DbSet<BankBranchEntity> BankBranches { get; set; }
        public DbSet<BankAccountEntity> BankAccounts { get; set; }
        public DbSet<PaymentOrderEntity> PaymentOrders { get; set; }
        public DbSet<ApplicationMessageTemplete> ApplicationMessage { get; set; }

        public DbSet<CoaTypeEntity> CoaTypes { get; set; }
        public DbSet<CoaEntity> Coas { get; set; }
        public DbSet<FinancialYearEntity> FinancialYears { get; set; }
        public DbSet<FinancialYearDetailEntity> FinancialYearDetails { get; set; }
        public DbSet<VoucherTypeEntity> VoucherTypes { get; set; }
        public DbSet<BatchEntity> Batches { get; set; }
        public DbSet<VoucherEntity> Vouchers { get; set; }
        public DbSet<VoucherDetailsEntity> VoucherDetails { get; set; }


    }// ReadDBContext Class end

}

