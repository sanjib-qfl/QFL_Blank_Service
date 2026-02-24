using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.FinancialYearDetail
{
    public class FinancialYearDetailUpdateRequestModel
    {
        public long Id { get; set; }
        public int SerialNumber { get; set; }
        public long FinancialYearId { get; set; }
        public DateTime PeriodStartDate { get; set; }
        public DateTime PeriodEndDate { get; set; }
        public bool IsClose { get; set; }
        public bool IsLock { get; set; }
        public long CompanyId { get; set; }
        public long BranchId { get; set; }
    }

    public class FinancialYearDetailUpdateRequestValidator
    : AbstractValidator<FinancialYearDetailUpdateRequestModel>
    {
        public FinancialYearDetailUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid Financial Year Detail Id.");

            RuleFor(x => x.SerialNumber)
                .GreaterThan(0)
                .WithMessage("Serial number must be greater than 0.");

            RuleFor(x => x.FinancialYearId)
                .GreaterThan(0)
                .WithMessage("Valid financial year is required.");

            RuleFor(x => x.PeriodStartDate)
                .NotEmpty()
                .WithMessage("Period start date is required.");

            RuleFor(x => x.PeriodEndDate)
                .NotEmpty()
                .WithMessage("Period end date is required.")
                .GreaterThan(x => x.PeriodStartDate)
                .WithMessage("Period end date must be greater than period start date.");

            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("Valid company is required.");

            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .WithMessage("Valid branch is required.");
        }
    }
}
