using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class BankBranchEntity : AuditEntity, IFilterAuditEntity
    {
        public long BankId { get; set; }
        public string BankBranchName { get; set; }

        // Navigation
        public BankEntity Bank { get; set; }
        public ICollection<BankAccountEntity> BankAccounts { get; set; } = new List<BankAccountEntity>();

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

    }
}
