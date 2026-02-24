using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QFinance.Domain.Models.CompanyBranch
{
    public class CompanyBranchUpdateRequestModel
    {
        public long Id { get; set; }

        [Required]
        public long CompanyId { get; set; }

        [Required]
        [StringLength(200)]
        public string CompanyBranchName { get; set; } = string.Empty;
    }

    public class CompanyBranchUpdateRequestValidator
    : AbstractValidator<CompanyBranchUpdateRequestModel>
    {
        public CompanyBranchUpdateRequestValidator()
        {
            // Id validation
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid branch Id.");

            // CompanyId validation
            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("Valid company is required.");

            // Branch name validation
            RuleFor(x => x.CompanyBranchName)
                .NotEmpty()
                .WithMessage("Company branch name is required.")
                .MaximumLength(200)
                .WithMessage("Company branch name cannot exceed 200 characters.");
        }
    }
}
