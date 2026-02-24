using QFinance.Domain.Pagination.Filter;
using QFinance.Domain.Pagination.Wreppers;

namespace QFinance.Domain.Pagination.Helper;

public static class PaginationHelper
{
    public static PagedResponse<List<T>> CreatePagedReponse<T>(List<T> pagedData, PaginationFilter validFilter, int totalRecords, IUriService uriService, string route)
    {
        var respose = new PagedResponse<List<T>>(pagedData, validFilter.PageNumber, validFilter.PageSize);
        var totalPages = totalRecords / (double)validFilter.PageSize;
        int roundedTotalPages = Convert.ToInt32(Math.Ceiling(totalPages));
        respose.FirstPage = 1;
        respose.LastPage = totalRecords / validFilter.PageSize;
        respose.TotalPages = roundedTotalPages;
        respose.TotalRecords = totalRecords;
        return respose;
    }
}