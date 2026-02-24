using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs.ChartOfAccount
{
    public class CoaDto
    {
        public long Id { get; set; }
        public string CoaName { get; set; }
        public long? ParentId { get; set; }
        public long? CoaTypeId { get; set; }
        public string Code { get; set; }

        public bool IsParent { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
