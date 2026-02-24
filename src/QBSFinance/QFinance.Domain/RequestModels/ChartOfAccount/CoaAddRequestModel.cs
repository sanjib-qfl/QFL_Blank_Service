using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.RequestModels.ChartOfAccount
{
    public class CoaAddRequestModel
    {
        public string CoaName { get; set; }
        public long? ParentId { get; set; } = 0;
        public long? CoaTypeId { get; set; }
        public string Code { get; set; }

        public bool IsParent { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }

    public class CoaAddRequestValidator : AbstractValidator<CoaAddRequestModel>
    {
        public CoaAddRequestValidator()
        {
            RuleFor(x => x.CoaName)
                .NotEmpty()
                .WithMessage("Chart of account name is required.")
                .MaximumLength(200)
                .WithMessage("Chart of account name cannot exceed 200 characters.");

            RuleFor(x => x.CoaTypeId)
                .GreaterThan(0)
                .When(x => x.CoaTypeId.HasValue)
                .WithMessage("Valid chart of account type is required.");
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Code is required.")
                .MaximumLength(50)
                .WithMessage("Code cannot exceed 50 characters.");            
            RuleFor(x => x.CompanyId)
                .NotNull()
                .WithMessage("Company is required.")
                .GreaterThan(0)
                .WithMessage("Valid company is required.");
            RuleFor(x => x.BranchId)
                .NotNull()
                .WithMessage("Branch is required.")
                .GreaterThan(0)
                .WithMessage("Valid branch is required.");
        }
    }
}
