using FluentValidation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.RequestModels.Company
{
    public class CompanyUpdateRequestModel : baseRequestModel
    {
        public long Id { get; set; }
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



    public class CompanyUpdateRequestValidator
    : AbstractValidator<CompanyUpdateRequestModel>
    {
        public CompanyUpdateRequestValidator()
        {
            // Id
            RuleFor(x => x.Id)
                .GreaterThan(0)
                .WithMessage("Invalid company Id.");

            // Company Name
            RuleFor(x => x.CompanyName)
                .NotEmpty()
                .WithMessage("Company name is required.")
                .MaximumLength(200)
                .WithMessage("Company name cannot exceed 200 characters.");

            // Sort Name
            RuleFor(x => x.SortName)
                .NotEmpty()
                .WithMessage("Short name is required.")
                .MaximumLength(50)
                .WithMessage("Short name cannot exceed 50 characters.");

            // Email
            RuleFor(x => x.Email)
                .EmailAddress()
                .When(x => !string.IsNullOrWhiteSpace(x.Email))
                .WithMessage("Invalid email format.");

            // Legal Name
            RuleFor(x => x.LegalName)
                .MaximumLength(200)
                .When(x => !string.IsNullOrWhiteSpace(x.LegalName))
                .WithMessage("Legal name cannot exceed 200 characters.");

            // Phone
            RuleFor(x => x.Phone)
                .MaximumLength(20)
                .When(x => !string.IsNullOrWhiteSpace(x.Phone))
                .WithMessage("Phone number is too long.");

            // Website
            RuleFor(x => x.WebsiteUrl)
                .NotEmpty()
                .WithMessage("Website URL is required.")
                .Must(BeValidUrl)
                .WithMessage("Invalid website URL.");

            // Address
            RuleFor(x => x.Address)
                .NotEmpty()
                .WithMessage("Address is required.")
                .MaximumLength(500)
                .WithMessage("Address cannot exceed 500 characters.");

            // Currency
            RuleFor(x => x.Currency)
                .NotEmpty()
                .WithMessage("Currency is required.")
                .MaximumLength(10)
                .WithMessage("Currency cannot exceed 10 characters.");

            // Status
            RuleFor(x => x.Status)
                .MaximumLength(50)
                .When(x => !string.IsNullOrWhiteSpace(x.Status));
        }

        private bool BeValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }

}
