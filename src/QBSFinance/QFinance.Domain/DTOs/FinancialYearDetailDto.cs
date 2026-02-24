using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class FinancialYearDetailDto
    {
        public long Id { get; set; }
        public int SerialNumber { get; set; }
        public long FinancialYearId { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public bool IsClose { get; set; }
        public bool IsLock { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
