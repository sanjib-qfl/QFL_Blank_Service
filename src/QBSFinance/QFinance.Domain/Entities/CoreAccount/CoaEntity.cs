using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class CoaEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        [StringLength(255)]
        public string CoaName { get; set; }

        // Self-referencing parent (0 = root)
        public long? ParentId { get; set; } = 0;

        [Required]
        public long CoaTypeId { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        public bool IsParent { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

        /* =========================
           Navigation Properties
           ========================= */

        // Parent COA
        [ForeignKey(nameof(ParentId))]
        public CoaEntity? Parent { get; set; }

        // Child COAs
        public ICollection<CoaEntity> Children { get; set; }

        // COA Type relation
        [ForeignKey(nameof(CoaTypeId))]
        public CoaTypeEntity CoaType { get; set; }

    }
}
