using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.FinancialYear
{
    public class FinancialYearUpdateRequestModel
    {
        public long Id { get; set; }

        public string FinancialYear { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsClose { get; set; }

        public bool IsLock { get; set; }

        public long CompanyId { get; set; }

        public long BranchId { get; set; }
    }

    public class FinancialYearUpdateRequestValidator
    : AbstractValidator<FinancialYearUpdateRequestModel>
    {
        public FinancialYearUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid financial year Id.");

            RuleFor(x => x.FinancialYear)
                .NotEmpty()
                .WithMessage("Financial year is required.")
                .MaximumLength(50)
                .Matches(@"^\d{4}-\d{4}$")
                .WithMessage("Financial year format must be YYYY-YYYY.");

            RuleFor(x => x.StartDate)
                .NotEmpty()
                .WithMessage("Start date is required.");

            RuleFor(x => x.EndDate)
                .NotEmpty()
                .WithMessage("End date is required.")
                .GreaterThan(x => x.StartDate)
                .WithMessage("End date must be greater than start date.");

            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("Valid company is required.");

            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .WithMessage("Valid branch is required.");
        }
    }
}
