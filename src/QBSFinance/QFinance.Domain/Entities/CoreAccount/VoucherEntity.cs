using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class VoucherEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        [StringLength(50)]
        public string VoucherNumber { get; set; }

        [Required]
        public long BatchId { get; set; }

        [Required]
        public long VoucherTypeId { get; set; }

        public double? TotalDr_Amount { get; set; }
        public double? TotalCr_Amount { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public long FinancialYearId { get; set; }

        [StringLength(50)]
        public string FinancialYear { get; set; }

        [StringLength(50)]
        public string FinancialPeriod { get; set; }

        
        public string Remarks { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

        /* =========================
           Navigation
           ========================= */

        [ForeignKey(nameof(BatchId))]
        public BatchEntity Batch { get; set; }

        public VoucherTypeEntity VoucherType { get; set; }

        [ForeignKey(nameof(FinancialYearId))]
        public FinancialYearEntity FinancialYearEntity { get; set; }

        public ICollection<VoucherDetailsEntity> VoucherDetails { get; set; }
    }
}
