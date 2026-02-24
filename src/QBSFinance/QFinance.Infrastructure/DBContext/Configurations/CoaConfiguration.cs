using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities.CoreAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class CoaConfiguration : IEntityTypeConfiguration<CoaEntity>
    {
        public void Configure(EntityTypeBuilder<CoaEntity> builder)
        {
            builder
                .HasOne(c => c.Parent)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
