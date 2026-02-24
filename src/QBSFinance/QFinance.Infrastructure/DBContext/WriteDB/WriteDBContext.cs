using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Domain.Entities.CoreAccount;

namespace QFinance.Infrastructure.DBContext.WriteDB
{
    public class WriteDBContext : BaseDbContext
    {
        public WriteDBContext(DbContextOptions options) : base(options)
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





        //Packet Manager Console commands for Entity Framework Core:

        // Migration command
        // Add-Migration <Migration_Name> -Project QFinance.Infrastructure -StartupProject QFinance.Api -Context WriteDbContext -OutputDir DBContext/WriteDB/Migrations

        // Update Database command
        // Update-Database -Project QFinance.Infrastructure -StartupProject QFinance.Api -Context ReadDbContext
        // Update-Database -Project QFinance.Infrastructure -StartupProject QFinance.Api -Context WriteDbContext



        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Bank → BankBranch (1 - many)
        //    modelBuilder.Entity<BankBranchEntity>()
        //        .HasOne(b => b.Bank)
        //        .WithMany(b => b.BankBranches)
        //        .HasForeignKey(b => b.BankId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    // BankBranch → BankAccount (1 - many)
        //    modelBuilder.Entity<BankAccountEntity>()
        //        .HasOne(a => a.BankBranch)
        //        .WithMany(b => b.BankAccounts)
        //        .HasForeignKey(a => a.BranchId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    // BankAccount → PaymentOrder (1 - many)
        //    modelBuilder.Entity<PaymentOrderEntity>()
        //        .HasOne(p => p.BankAccountEntity)
        //        .WithMany(a => a.PaymentOrders)
        //        .HasForeignKey(p => p.BankAccountId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<CoaEntity>()
        //        .HasOne(c => c.Parent)
        //        .WithMany(c => c.Children)
        //        .HasForeignKey(c => c.ParentId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<FinancialYearDetailEntity>()
        //        .HasOne(d => d.FinancialYear)
        //        .WithMany(y => y.FinancialYearDetails)
        //        .HasForeignKey(d => d.FinancialYearId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<VoucherEntity>()
        //        .HasOne(v => v.Batch)
        //        .WithMany(b => b.Vouchers)
        //        .HasForeignKey(v => v.BatchId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<VoucherEntity>()
        //        .HasOne(v => v.VoucherType)
        //        .WithMany(t => t.Vouchers)
        //        .HasForeignKey(v => v.Voucher_Type_Id)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<VoucherEntity>()
        //        .HasOne(v => v.FinancialYearEntity)
        //        .WithMany()
        //        .HasForeignKey(v => v.FinancialYearId)
        //        .OnDelete(DeleteBehavior.Restrict);

        //    modelBuilder.Entity<VoucherDetailsEntity>()
        //        .HasOne(d => d.Voucher)
        //        .WithMany(v => v.VoucherDetails)
        //        .HasForeignKey(d => d.VoucherId)
        //        .OnDelete(DeleteBehavior.Cascade);

        //    modelBuilder.Entity<VoucherDetailsEntity>()
        //        .HasIndex(d => new { d.VoucherId, d.SerialNumber })
        //        .IsUnique();




        //    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        //    {
        //        if (typeof(AuditEntity).IsAssignableFrom(entityType.ClrType))
        //        {
        //            var method = typeof(WriteDBContext)
        //                .GetMethod(nameof(SetSoftDeleteFilter),
        //                    BindingFlags.NonPublic | BindingFlags.Static)
        //                ?.MakeGenericMethod(entityType.ClrType);

        //            method?.Invoke(null, new object[] { modelBuilder });
        //        }
        //    }

        //}// OnModelCreating Method end

        //private static void SetSoftDeleteFilter<TEntity>(ModelBuilder builder)
        //where TEntity : AuditEntity
        //{
        //    builder.Entity<TEntity>()
        //        .HasQueryFilter(e => !e.IsDeleted);
        //}

    }// WriteDBContext class end
}
