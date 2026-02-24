using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class FinancialYearDetailEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        public int SerialNumber { get; set; }

        [Required]
        public long FinancialYearId { get; set; }   // bigint

        [Required]
        [DataType(DataType.Date)]
        public DateTime PeriodStartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PeriodEndDate { get; set; }

        public bool IsClose { get; set; } = false;

        public bool IsLock { get; set; } = false;

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

        /* =========================
           Navigation Property
           ========================= */

        [ForeignKey(nameof(FinancialYearId))]
        public FinancialYearEntity FinancialYear { get; set; }


    }
}
