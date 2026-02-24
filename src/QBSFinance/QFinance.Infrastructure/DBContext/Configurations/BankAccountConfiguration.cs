using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccountEntity>
    {
        public void Configure(EntityTypeBuilder<BankAccountEntity> builder)
        {
            builder
            .HasOne(a => a.BankBranch)
            .WithMany(b => b.BankAccounts)
            .HasForeignKey(a => a.BankBranchId)
            .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasQueryFilter(a => !a.IsDeleted);
        }
    }
}
