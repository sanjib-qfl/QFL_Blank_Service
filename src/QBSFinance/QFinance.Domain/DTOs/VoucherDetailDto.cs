using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class VoucherDetailDto
    {
        public long Id { get; set; }
        public int SerialNumber { get; set; }
        public long VoucherId { get; set; }

        public long CoaId { get; set; }

        public string CoaName { get; set; }

        public double? DrAmount { get; set; }

        public double? CrAmount { get; set; }

        public string Description { get; set; }

        public long? CompanyId { get; set; }

        public long? BranchId { get; set; }
    }
}
