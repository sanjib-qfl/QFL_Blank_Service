using System;
using System.Collections.Generic;
using System.Text;

namespace QFinance.Domain.Entities
{
    public class ApplicationMessageTemplete : AuditEntity, IFilterAuditEntity
    {
        public string? TempleteName { get; set; }
        public int MessageCode { get; set; } = 0;
        public string? Message { get; set; }
        public bool Status { get; set; } = true;
        public int StatusCode { get; set; } = 0;
        public bool IsSmsSend { get; set; } = false;
        public string? SmsSubject { get; set; }
        public string? SmsBody { get; set; }
        public bool IsEmailSend { get; set; } = false;
        public string? EmailSubject { get; set; }
        public string? EmailBody { get; set; }
        public long? CompanyId { get; set; }
        public long? BranchId { get; set; }
    }
}
