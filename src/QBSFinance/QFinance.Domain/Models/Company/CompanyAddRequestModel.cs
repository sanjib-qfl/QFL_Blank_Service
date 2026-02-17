using System.ComponentModel.DataAnnotations;

namespace QFinance.Domain.Models.Company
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
}
