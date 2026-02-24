using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class VoucherDetailsEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        public int SerialNumber { get; set; }

        [Required]
        public long VoucherId { get; set; }

        [Required]
        public long CoaId { get; set; }

        public double? DrAmount { get; set; }
        public double? CrAmount { get; set; }

        public string Description { get; set; }

        public string? PONumber { get; set; }
        public string? GRNNumber { get; set; }
        public long? EmployerId { get; set; }
        public string? Supplaier { get; set; }
        public string? Customer { get; set; }
        public string? LCNNumber { get; set; }
        public string? DocumentNumber { get; set; }
        public string? OptionalField { get; set; }


        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

        /* =========================
           Navigation
           ========================= */

        [ForeignKey(nameof(VoucherId))]
        public VoucherEntity Voucher { get; set; }

        [ForeignKey(nameof(CoaId))]
        public CoaEntity Coa { get; set; }
    }
}
