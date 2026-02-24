using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.Entities.CoreAccount
{
    public class CoaTypeEntity : AuditEntity, IFilterAuditEntity
    {
        [Required]
        [StringLength(50)]
        public string Title { get; set; }

        [Required]
        [StringLength(50)]
        public string ItemType { get; set; }

        [Required]
        [StringLength(50)]
        public string DefaultBalance { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
