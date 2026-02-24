using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class FinancialYearEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        [StringLength(50)]
        public string FinancialYear { get; set; }   // nvarchar

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }      // date

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }        // date

        public bool IsClose { get; set; } = false;   // true / false

        public bool IsLock { get; set; } = false;    // true / false
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

        /* =========================
          Navigation Property
          ========================= */

            public ICollection<FinancialYearDetailEntity> FinancialYearDetails { get; set; }
    }
}
