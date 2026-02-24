using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.RequestModels.ChartOfAccount
{
    public class CoaUpdateRequestModel
    {
        public long Id { get; set; }
        public string CoaName { get; set; }
        public long? ParentId { get; set; }
        public long? CoaTypeId { get; set; }
        public string Code { get; set; }

        public bool IsParent { get; set; }

        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }

    }

    public class CoaUpdateRequestValidator : AbstractValidator<CoaUpdateRequestModel>
    {
        public CoaUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid chart of account type Id.");
            RuleFor(x => x.CoaName)
                .NotEmpty()
                .WithMessage("Chart of account name is required.")
                .MaximumLength(200)
                .WithMessage("Chart of account name cannot exceed 200 characters.");
            RuleFor(x => x.ParentId)
                .GreaterThan(0)
                .When(x => x.ParentId.HasValue)
                .WithMessage("Valid parent chart of account is required.");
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
