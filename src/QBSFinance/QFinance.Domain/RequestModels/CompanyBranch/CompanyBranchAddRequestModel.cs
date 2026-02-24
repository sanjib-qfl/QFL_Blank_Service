using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace QFinance.Domain.Models.CompanyBranch
{
    public class CompanyBranchAddRequestModel
    {
        [Required]
        public long CompanyId { get; set; }

        [Required]
        [StringLength(200)]
        public string CompanyBranchName { get; set; } = string.Empty;
    }

    public class CompanyBranchAddRequestValidator
    : AbstractValidator<CompanyBranchAddRequestModel>
    {
        public CompanyBranchAddRequestValidator()
        {
            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .WithMessage("Valid company is required.");

            RuleFor(x => x.CompanyBranchName)
                .NotEmpty()
                .WithMessage("Company branch name is required.")
                .MaximumLength(200)
                .WithMessage("Company branch name cannot exceed 200 characters.");
        }
    }
}
