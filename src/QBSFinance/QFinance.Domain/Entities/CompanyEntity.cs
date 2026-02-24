using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class CompanyEntity : AuditEntity
    {

        [Required]
        public string CompanyName { get; set; } = null!;

        public string? Email { get; set; }

        [Required]
        public string SortName { get; set; } = null!;

        public string? LegalName { get; set; }

        public string? Phone { get; set; }

        [Required]
        public string WebsiteUrl { get; set; } = null!;

        public string? LogoUpload { get; set; }

        public string? AdditionalFile { get; set; }

        [Required]
        public string Address { get; set; } = null!;

        public string? Status { get; set; }

        [Required]
        public string Currency { get; set; } = null!;


        // Navigation
        public ICollection<CompanyBranchEntity> CompanyBranches { get; set; }
            = new List<CompanyBranchEntity>();
        
    }
}
