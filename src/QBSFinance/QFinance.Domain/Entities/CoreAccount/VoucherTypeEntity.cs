using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class VoucherTypeEntity : AuditEntity, IFilterAuditEntity
{
        [Required]
        [StringLength(100)]
        public string VoucherTypeName { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

        /* =========================
           Navigation
           ========================= */
        public ICollection<VoucherEntity> Vouchers { get; set; }
    }
}

