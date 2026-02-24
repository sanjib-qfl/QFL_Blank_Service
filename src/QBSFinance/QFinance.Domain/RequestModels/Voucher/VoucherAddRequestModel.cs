using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.Voucher
{
    public class VoucherAddRequestModel
    {
        public string VoucherNumber { get; set; }

        public long BatchId { get; set; }

        public long VoucherTypeId { get; set; }

        public double? TotalDrAmount { get; set; }

        public double? TotalCrAmount { get; set; }

        public DateTime Date { get; set; }

        public long FinancialYearId { get; set; }

        public string FinancialYear { get; set; }

        public string FinancialPeriod { get; set; }

        public string Remarks { get; set; }

        public long? CompanyId { get; set; }

        public long? BranchId { get; set; }
    }

    public class VoucherAddRequestValidator
        : AbstractValidator<VoucherAddRequestModel>
    {
        public VoucherAddRequestValidator()
        {
            RuleFor(x => x.VoucherNumber)
                .NotEmpty().WithMessage("Voucher Number is required.")
                .MaximumLength(50).WithMessage("Voucher Number must not exceed 50 characters.");

            RuleFor(x => x.BatchId)
                .GreaterThan(0).WithMessage("Valid Batch Id is required.");

            RuleFor(x => x.VoucherTypeId)
                .GreaterThan(0).WithMessage("Valid Voucher Type Id is required.");

            RuleFor(x => x.FinancialYearId)
                .GreaterThan(0).WithMessage("Valid Financial Year Id is required.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Voucher Date is required.")
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("Voucher Date cannot be in the future.");

            RuleFor(x => x.TotalDrAmount)
                .NotNull().WithMessage("Total Debit Amount is required.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Total Debit Amount must be greater than or equal to zero.");

            RuleFor(x => x.TotalCrAmount)
                .NotNull().WithMessage("Total Credit Amount is required.")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Total Credit Amount must be greater than or equal to zero.");

            RuleFor(x => x)
                .Must(x => x.TotalDrAmount == x.TotalCrAmount)
                .WithMessage("Total Debit and Total Credit amounts must be equal.");

            RuleFor(x => x.FinancialYear)
                .MaximumLength(50)
                .WithMessage("Financial Year must not exceed 50 characters.");

            RuleFor(x => x.FinancialPeriod)
                .MaximumLength(50)
                .WithMessage("Financial Period must not exceed 50 characters.");

            RuleFor(x => x.CompanyId)
                .GreaterThan(0)
                .When(x => x.CompanyId.HasValue)
                .WithMessage("Company Id must be greater than 0.");

            RuleFor(x => x.BranchId)
                .GreaterThan(0)
                .When(x => x.BranchId.HasValue)
                .WithMessage("Branch Id must be greater than 0.");
        }
    }
}
