using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class BankEntity : AuditEntity
    {
        public string BankName { get; set; }
        public string BankCode { get; set; }

        // Navigation
        public ICollection<BankBranchEntity> BankBranches { get; set; } = new List<BankBranchEntity>();
    }
}
