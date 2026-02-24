using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities.CoreAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class VoucherConfiguration : IEntityTypeConfiguration<VoucherEntity>
    {
        public void Configure(EntityTypeBuilder<VoucherEntity> builder)
        {
            builder
                .HasOne(v => v.Batch)
                .WithMany(b => b.Vouchers)
                .HasForeignKey(v => v.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(v => v.VoucherType)
                .WithMany(t => t.Vouchers)
                .HasForeignKey(v => v.VoucherTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(v => v.FinancialYearEntity)
                .WithMany()
                .HasForeignKey(v => v.FinancialYearId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
