using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class BatchDto
    {
        public long Id { get; set; }
        public string BatchName { get; set; }
        public double? BatchDr { get; set; }
        public double? BatchCr { get; set; }
        public int? No_of_voucher { get; set; }
        public bool Is_Lock { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
