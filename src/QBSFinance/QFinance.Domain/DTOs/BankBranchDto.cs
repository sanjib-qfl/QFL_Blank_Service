using QFinance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class BankBranchDto
    {
        public long Id { get; set; }
        public string BankBranchName { get; set; }
        public long BankId { get; set; }
        public string BankName { get; set; }
        //public BankDto Bank { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }


    }
}
