using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.RequestModels.Batch
{
    public class BatchUpdateRequestModel
    {
        public long Id { get; set; }
        [Required]
        public string BatchName { get; set; }
        [Required]
        public double? BatchDr { get; set; }
        [Required]
        public double? BatchCr { get; set; }
        [Required]
        public int? No_of_voucher { get; set; }
        [Required]
        public bool Is_Lock { get; set; }
        [Required]
        public long? CompanyId { get; set; }
        [Required]
        public long? BranchId { get; set; }
    }

    public class BatchUpdateRequestValidator : AbstractValidator<BatchUpdateRequestModel>
    {
        public BatchUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid batch Id.");
            RuleFor(x => x.BatchName)
                .NotEmpty()
                .WithMessage("Batch name is required.")
                .MaximumLength(100)
                .WithMessage("Batch name cannot exceed 100 characters.");

            RuleFor(x => x.BatchDr)
                .NotNull()
                .WithMessage("Batch Dr is required.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Batch Dr can not be negative.");

            RuleFor(x => x.BatchCr)
                .NotNull()
                .WithMessage("Batch Cr is required.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Batch Cr can not be negative.");

            RuleFor(x => x.No_of_voucher)
                .NotNull()
                .WithMessage("No of Voucher is required.")
                .GreaterThan(0)
                .WithMessage("Invalid no of voucher.");

            RuleFor(x => x.Is_Lock)
                .Equal(false)
                .WithMessage("Batch must be unlocked when created.");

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
