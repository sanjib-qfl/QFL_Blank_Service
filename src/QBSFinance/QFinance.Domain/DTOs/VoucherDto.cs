using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class VoucherDto
    {
        public long Id { get; set; }

        public string VoucherNumber { get; set; }

        public long BatchId { get; set; }

        public string BatchName { get; set; }

        public long VoucherTypeId { get; set; }

        public string VoucherTypeName { get; set; }

        public double? TotalDrAmount { get; set; }

        public double? TotalCrAmount { get; set; }

        public DateTime Date { get; set; }

        public long FinancialYearId { get; set; }

        public string FinancialYear { get; set; }

        public string FinancialPeriod { get; set; }

        public string Remarks { get; set; }

        public long? CompanyId { get; set; }

        public long? BranchId { get; set; }

    }
}
