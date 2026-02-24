using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace QFinance.Domain.RequestModels.Company
{
    public class CompanyAddRequestModel : baseRequestModel
    {
        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; } = null!;

        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string SortName { get; set; } = null!;

        [MaxLength(200)]
        public string? LegalName { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [Required]
        [Url]
        public string WebsiteUrl { get; set; } = null!;

        public string? LogoUpload { get; set; }

        public string? AdditionalFile { get; set; }

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = null!;

        public string? Status { get; set; }

        [Required]
        [MaxLength(10)]
        public string Currency { get; set; } = null!;
    }

    public class baseRequestModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
    }

    public class CompanyAddRequestValidator
    : AbstractValidator<CompanyAddRequestModel>
    {
        public CompanyAddRequestValidator()
        {
            RuleFor(x => x.CompanyName)
                .NotEmpty().WithMessage("Company name is required.")
                .MaximumLength(200);

            RuleFor(x => x.SortName)
                .NotEmpty().WithMessage("Short name is required.")
                .MaximumLength(50);

            RuleFor(x => x.WebsiteUrl)
                .NotEmpty().WithMessage("Website URL is required.")
                .Must(BeAValidUrl)
                .WithMessage("Website URL is invalid.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required.")
                .MaximumLength(500);

            RuleFor(x => x.Currency)
                .NotEmpty().WithMessage("Currency is required.")
                .MaximumLength(10);

            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage("Invalid email format.");

            RuleFor(x => x.Phone)
                .MaximumLength(20);

            RuleFor(x => x.LegalName)
                .MaximumLength(200);

            RuleFor(x => x.Status)
                .MaximumLength(50);
        }

        private bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}