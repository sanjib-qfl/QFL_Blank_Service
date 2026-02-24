using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class VoucherTypeDto
    {
        public long Id { get; set; }

        public string VoucherTypeName { get; set; }

        public string Code { get; set; }

        public long? CompanyId { get; set; }

        public long? BranchId { get; set; }

        // Audit Info
        public DateTime CreatedAt { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string UpdatedBy { get; set; }
    }
}
