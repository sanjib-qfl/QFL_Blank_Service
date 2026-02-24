using QFinance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class CompanyBranchDto : AuditEntity
    {
        public long Id { get; set; }
        public long CompanyId { get; set; }
        public string ComapnyBranchName { get; set; }
    }
}
