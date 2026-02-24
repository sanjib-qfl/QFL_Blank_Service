using FluentValidation;
using System;

namespace QFinance.Domain.RequestModels.BankAccount
{
    public class BankAccountUpdateRequestModel
    {
        public long Id { get; set; }

        public string BankName { get; set; } = null!;
        public long? BankAccountId { get; set; }
        public long BankBranchId { get; set; }
        public string BranchName { get; set; } = null!;
        public string TypeOfAccount { get; set; } = null!;
        public string AccountNo { get; set; } = null!;
        public string? COAMapping { get; set; }
        public decimal CurrentBalance { get; set; }
        public string? LoanId { get; set; }
        public string? RoutingNumber { get; set; }
        public decimal InterestRate { get; set; }
        public string? Tenure { get; set; }
        public DateTime? StartDate { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? AmortizationSchedule { get; set; }
        public string? RepaymentFrequency { get; set; }
        public DateTime? RepaymentDayNumber { get; set; }
        public string? LoanStatus { get; set; }
        public string? CorporateSupportingPerson { get; set; }
        public string ContactNumber { get; set; } = null!;
        public string? Address { get; set; }
        public string? Remarks { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }

    public class BankAccountUpdateRequestValidator
    : AbstractValidator<BankAccountUpdateRequestModel>
    {
        public BankAccountUpdateRequestValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid Id.");

            RuleFor(x => x.BankName)
                .NotEmpty()
                .WithMessage("Bank name is required.")
                .MaximumLength(200);

            RuleFor(x => x.BankBranchId)
                .GreaterThan(0)
                .WithMessage("Valid Bank Branch is required.");

            RuleFor(x => x.TypeOfAccount)
                .NotEmpty()
                .WithMessage("Type of account is required.");

            RuleFor(x => x.AccountNo)
                .NotEmpty()
                .WithMessage("Account number is required.")
                .MaximumLength(100);

            RuleFor(x => x.ContactNumber)
                .NotEmpty()
                .WithMessage("Contact number is required.");

            RuleFor(x => x.CurrentBalance)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Current balance cannot be negative.");

            RuleFor(x => x.InterestRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Interest rate cannot be negative.");

            RuleFor(x => x.OutstandingBalance)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Outstanding balance cannot be negative.");
        }
    }
}