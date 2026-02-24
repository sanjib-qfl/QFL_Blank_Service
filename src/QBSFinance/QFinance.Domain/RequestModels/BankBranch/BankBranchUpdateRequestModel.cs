using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.BankBranch
{
    public class BankBranchUpdateRequestModel
    {
        public long Id { get; set; }
        public string BankBranchName { get; set; }
        public long BankId { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }

    public class BankBranchUpdateRequestValidator
    : AbstractValidator<BankBranchUpdateRequestModel>
    {
        public BankBranchUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid bank branch Id.");

            RuleFor(x => x.BankBranchName)
                .NotEmpty()
                .WithMessage("Bank branch name is required.")
                .MaximumLength(200)
                .WithMessage("Bank branch name cannot exceed 200 characters.");

            RuleFor(x => x.BankId)
                .GreaterThan(0)
                .WithMessage("Valid bank is required.");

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
