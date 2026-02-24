using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.FinancialYear
{
    public class FinancialYearAddRequestModel
    {
        public string FinancialYear { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsClose { get; set; } = false;

        public bool IsLock { get; set; } = false;

        public long CompanyId { get; set; }

        public long BranchId { get; set; }
    }

    public class FinancialYearAddRequestValidator
    : AbstractValidator<FinancialYearAddRequestModel>
    {
        public FinancialYearAddRequestValidator()
        {
            RuleFor(x => x.FinancialYear)
                .NotEmpty()
                .WithMessage("Financial year is required.")
                .MaximumLength(50)
                .WithMessage("Financial year cannot exceed 50 characters.")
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
