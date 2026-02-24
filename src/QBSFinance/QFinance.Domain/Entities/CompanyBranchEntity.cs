using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class CompanyBranchEntity : AuditEntity
    {
        public long Id { get; set; }
        public long CompanyId {  get; set; }
        public string ComapnyBranchName { get; set; }


        // Navigation
        public CompanyEntity Company { get; set; } = null!;
    }
}
