using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class BankAccountEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        public string BankName { get; set; } = null!;

        public long? BankAccountId { get; set; }

        [Required]
        public long BankBranchId { get; set; }

        [Required]
        public string BranchName { get; set; } = null!;

        [Required]
        public string TypeOfAccount { get; set; } = null!;

        [Required]
        public string AccountNo { get; set; } = null!;

        public string? COAMapping { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentBalance { get; set; } = 0.0m;

        public string? LoanId { get; set; }

        [StringLength(20)]
        public string? RoutingNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InterestRate { get; set; } = 0.0m;

        [StringLength(255)]
        public string? Tenure { get; set; }

        public DateTime? StartDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OutstandingBalance { get; set; } = 0.0m;

        public DateTime? AmortizationSchedule { get; set; }

        public string? RepaymentFrequency { get; set; }

        public DateTime? RepaymentDayNumber { get; set; }

        [StringLength(20)]
        public string? LoanStatus { get; set; }

        [StringLength(255)]
        public string? CorporateSupportingPerson { get; set; }

        [Required]
        [StringLength(13)]
        public string ContactNumber { get; set; } = null!;

        public string? Address { get; set; }

        public string? Remarks { get; set; }


        // Navigation
        public BankBranchEntity BankBranch { get; set; }

        public ICollection<PaymentOrderEntity> PaymentOrders { get; set; } = new List<PaymentOrderEntity>();
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
