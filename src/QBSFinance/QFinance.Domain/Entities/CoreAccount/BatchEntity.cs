using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class BatchEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        [StringLength(100)]
        public string BatchName { get; set; }

        public double? BatchDr { get; set; }
        public double? BatchCr { get; set; }

        public int? No_of_voucher { get; set; }

        public bool Is_Lock { get; set; } = false;

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }


        /* =========================
           Navigation
           ========================= */
        public ICollection<VoucherEntity> Vouchers { get; set; }
    }
}
