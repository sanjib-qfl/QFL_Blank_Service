using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class CompanyBranchEntity 
    {
        public long Id { get; set; }
        public long CompanyId {  get; set; }
        public string ComapnyBranchName { get; set; }

        public bool IsActive { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public string? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        // Navigation
        public CompanyEntity Company { get; set; } = null!;
    }
}
