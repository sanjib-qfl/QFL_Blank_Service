using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public abstract class AuditEntity
    {
        public long Id { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt{ get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }

}
