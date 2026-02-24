using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class PaymentOrderEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string BankAccount { get; set; } = null!;

        [Required]
        public long BankAccountId { get; set; }

        public string? PaymentPurpose { get; set; }

        public string? PaymentThrough { get; set; }

        public string? AdvancedIssueTo { get; set; }

        public string? GLAccount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaymentAmountDr { get; set; } = 0.0m;

        public string? PO { get; set; }

        public string? Supplier { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountToPay { get; set; } = 0.0m;

        public string? FavouringName { get; set; }

        public string? InstNo { get; set; }

        public DateTime? InstDate { get; set; }

        // Navigation
        public BankAccountEntity BankAccountEntity { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
