using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.RequestModels.VoucherType
{
    public class VoucherTypeUpdateRequestModel
    {
        public long Id { get; set; }
        public string VoucherTypeName { get; set; }
        public string Code { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
    public class VoucherTypeUpdateValidator
        : AbstractValidator<VoucherTypeUpdateRequestModel>
    {
        public VoucherTypeUpdateValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Valid Voucher Type Id is required.");

            RuleFor(x => x.VoucherTypeName)
                .NotEmpty().WithMessage("Voucher Type Name is required.")
                .MaximumLength(100).WithMessage("Voucher Type Name must not exceed 100 characters.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Voucher Code is required.")
                .MaximumLength(50).WithMessage("Voucher Code must not exceed 50 characters.");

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
