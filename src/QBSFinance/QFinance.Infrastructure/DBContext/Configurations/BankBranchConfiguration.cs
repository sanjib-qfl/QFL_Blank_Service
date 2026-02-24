using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class BankBranchConfiguration : IEntityTypeConfiguration<BankBranchEntity>
    {
        public void Configure(EntityTypeBuilder<BankBranchEntity> builder)
        {
            builder
            .HasOne(b => b.Bank)
            .WithMany(b => b.BankBranches)
            .HasForeignKey(b => b.BankId)
            .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasQueryFilter(b => !b.IsDeleted);
        }
    }
}
