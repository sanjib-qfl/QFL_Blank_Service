using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class BankAccountDto
    {
        public long Id { get; set; }

        public string BankName { get; set; } = null!;
        public long? BankAccountId { get; set; }
        public long BankBranchId { get; set; }
        public string BranchName { get; set; } = null!;
        public string TypeOfAccount { get; set; } = null!;
        public string AccountNo { get; set; } = null!;
        public string? COAMapping { get; set; }
        public decimal CurrentBalance { get; set; }
        public string? LoanId { get; set; }
        public string? RoutingNumber { get; set; }
        public decimal InterestRate { get; set; }
        public string? Tenure { get; set; }
        public DateTime? StartDate { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? AmortizationSchedule { get; set; }
        public string? RepaymentFrequency { get; set; }
        public DateTime? RepaymentDayNumber { get; set; }
        public string? LoanStatus { get; set; }
        public string? CorporateSupportingPerson { get; set; }
        public string ContactNumber { get; set; } = null!;
        public string? Address { get; set; }
        public string? Remarks { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
