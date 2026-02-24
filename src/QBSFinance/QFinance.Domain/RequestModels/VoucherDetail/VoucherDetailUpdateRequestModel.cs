using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.VoucherDetail
{
    public class VoucherDetailUpdateRequestModel
    {
        public long Id { get; set; }

        public int SerialNumber { get; set; }

        public long VoucherId { get; set; }

        public long CoaId { get; set; }

        public double? DrAmount { get; set; }

        public double? CrAmount { get; set; }

        public string Description { get; set; }

        public long? CompanyId { get; set; }

        public long? BranchId { get; set; }
    }

    public class VoucherDetailUpdateRequestValidator
        : AbstractValidator<VoucherDetailUpdateRequestModel>
    {
        public VoucherDetailUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Valid Voucher Detail Id is required.");

            RuleFor(x => x.SerialNumber)
                .GreaterThan(0)
                .WithMessage("Serial Number must be greater than 0.");

            RuleFor(x => x.VoucherId)
                .GreaterThan(0)
                .WithMessage("Valid Voucher Id is required.");

            RuleFor(x => x.CoaId)
                .GreaterThan(0)
                .WithMessage("Valid Account (COA) Id is required.");

            RuleFor(x => x)
                .Must(x =>
                    (x.DrAmount.HasValue && x.DrAmount > 0 && (!x.CrAmount.HasValue || x.CrAmount == 0)) ||
                    (x.CrAmount.HasValue && x.CrAmount > 0 && (!x.DrAmount.HasValue || x.DrAmount == 0))
                )
                .WithMessage("Either Debit or Credit amount must be provided, but not both.");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description must not exceed 500 characters.");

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
