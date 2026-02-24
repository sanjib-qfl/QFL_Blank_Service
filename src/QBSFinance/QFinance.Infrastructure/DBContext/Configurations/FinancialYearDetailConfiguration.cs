using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities.CoreAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class FinancialYearDetailConfiguration
    : IEntityTypeConfiguration<FinancialYearDetailEntity>
    {
        public void Configure(EntityTypeBuilder<FinancialYearDetailEntity> builder)
        {
            builder
                .HasOne(d => d.FinancialYear)
                .WithMany(y => y.FinancialYearDetails)
                .HasForeignKey(d => d.FinancialYearId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
