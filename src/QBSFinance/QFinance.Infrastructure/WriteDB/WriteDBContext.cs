using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Infrastructure.ReadDB;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace QFinance.Infrastructure.WriteDB
{
    public class WriteDBContext : DbContext
    {
        public WriteDBContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<BankEntity> Banks { get; set; }
        public DbSet<BankBranchEntity> BankBranches { get; set; }
        public DbSet<CompanyEntity> Companies { get; set; }
        public DbSet<CompanyBranchEntity> CompanyBranches { get; set; }
        public DbSet<BankAccountEntity> BankAccounts { get; set; }
        public DbSet<PaymentOrderEntity> PaymentOrders { get; set; }
        public DbSet<ApplicationMessageTemplete> ApplicationMessage { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Bank → BankBranch (1 - many)
            modelBuilder.Entity<BankBranchEntity>()
                .HasOne(b => b.Bank)
                .WithMany(b => b.BankBranches)
                .HasForeignKey(b => b.BankId)
                .OnDelete(DeleteBehavior.Restrict);

            // BankBranch → BankAccount (1 - many)
            modelBuilder.Entity<BankAccountEntity>()
                .HasOne(a => a.BankBranch)
                .WithMany(b => b.BankAccounts)
                .HasForeignKey(a => a.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            // BankAccount → PaymentOrder (1 - many)
            modelBuilder.Entity<PaymentOrderEntity>()
                .HasOne(p => p.BankAccountEntity)
                .WithMany(a => a.PaymentOrders)
                .HasForeignKey(p => p.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<CompanyEntity>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.CompanyName)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.SortName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Currency)
                      .IsRequired()
                      .HasMaxLength(10);

                // Company → CompanyBranch (1 - many)
                entity.HasMany(e => e.CompanyBranches)
                      .WithOne(b => b.Company)
                      .HasForeignKey(b => b.CompanyId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CompanyBranchEntity>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.ComapnyBranchName)
                      .IsRequired()
                      .HasMaxLength(200);
            });

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(AuditEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var method = typeof(WriteDBContext)
                        .GetMethod(nameof(SetSoftDeleteFilter),
                            BindingFlags.NonPublic | BindingFlags.Static)
                        ?.MakeGenericMethod(entityType.ClrType);

                    method?.Invoke(null, new object[] { modelBuilder });
                }
            }

        }// OnModelCreating Method end

        private static void SetSoftDeleteFilter<TEntity>(ModelBuilder builder)
        where TEntity : AuditEntity
        {
            builder.Entity<TEntity>()
                .HasQueryFilter(e => !e.IsDeleted);
        }
    }// WriteDBContext class end
}
