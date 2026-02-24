using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class BankEntity : AuditEntity, IFilterAuditEntity
    {
        public string BankName { get; set; }
        public string BankCode { get; set; }

        // Navigation
        public ICollection<BankBranchEntity> BankBranches { get; set; } = new List<BankBranchEntity>();

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
