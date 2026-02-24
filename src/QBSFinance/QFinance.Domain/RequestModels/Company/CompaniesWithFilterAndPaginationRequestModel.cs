using QFinance.Domain.Pagination.Filter;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace QFinance.Domain.RequestModels.Company
{
    public class CompaniesWithFilterAndPaginationRequestModel : PaginationFilter
    {
        public string? CompanyName { get; set; } = null!;

        public string? Email { get; set; }

        public string? SortName { get; set; } = null!;

        public string? Phone { get; set; }
    }
}
