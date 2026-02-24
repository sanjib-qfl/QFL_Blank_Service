using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities.CoreAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class VoucherDetailsConfiguration
    : IEntityTypeConfiguration<VoucherDetailsEntity>
    {
        public void Configure(EntityTypeBuilder<VoucherDetailsEntity> builder)
        {
            builder
                .HasOne(d => d.Voucher)
                .WithMany(v => v.VoucherDetails)
                .HasForeignKey(d => d.VoucherId)
                .OnDelete(DeleteBehavior.Cascade);

            builder
                .HasIndex(d => new { d.VoucherId, d.SerialNumber })
                .IsUnique();
        }
    }
}
