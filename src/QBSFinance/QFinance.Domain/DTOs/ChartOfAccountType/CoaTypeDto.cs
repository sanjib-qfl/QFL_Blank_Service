using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs.ChartOfAccountType
{
    public class CoaTypeDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string ItemType { get; set; }
        public string DefaultBalance { get; set; }
        public string Code { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
