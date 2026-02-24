using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QFinance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Infrastructure.DBContext.Configurations
{
    public class PaymentOrderConfiguration
    : IEntityTypeConfiguration<PaymentOrderEntity>
    {
        public void Configure(EntityTypeBuilder<PaymentOrderEntity> builder)
        {
            builder
                .HasOne(p => p.BankAccountEntity)
                .WithMany(a => a.PaymentOrders)
                .HasForeignKey(p => p.BankAccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
