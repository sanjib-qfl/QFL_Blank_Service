using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.Models.Bank
{
    public class BankAddRequestModel
    {
        [Required]
        public string BankName { get; set; }
        [Required]
        public string BankCode { get; set; }
        [Required]
        public long? CompanyId { get; set; }
        [Required]
        public long? BranchId { get; set; }
    }

    public class BankAddRequestValidator
    : AbstractValidator<BankAddRequestModel>
    {
        public BankAddRequestValidator()
        {
            RuleFor(x => x.BankName)
                .NotEmpty()
                .WithMessage("Bank name is required.")
                .MaximumLength(200)
                .WithMessage("Bank name cannot exceed 200 characters.");

            RuleFor(x => x.BankCode)
                .NotEmpty()
                .WithMessage("Bank code is required.")
                .MaximumLength(50)
                .WithMessage("Bank code cannot exceed 50 characters.");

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
