using QFinance.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.DTOs
{
    public class CompanyDto : AuditEntity
    {
        public long Id { get; set; }
        public string CompanyName { get; set; } = null!;
        public string? Email { get; set; }
        public string SortName { get; set; } = null!;
        public string? LegalName { get; set; }
        public string? Phone { get; set; }
        public string WebsiteUrl { get; set; } = null!;
        public string? LogoUpload { get; set; }
        public string? AdditionalFile { get; set; }
        public string Address { get; set; } = null!;
        public string? Status { get; set; }
        public string Currency { get; set; } = null!;
    }
}
