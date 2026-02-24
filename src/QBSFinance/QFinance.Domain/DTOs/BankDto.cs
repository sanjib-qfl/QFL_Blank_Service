using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class BankDto
    {
        public long Id { get; set; }
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

    }
}
