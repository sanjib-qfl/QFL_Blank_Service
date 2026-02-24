namespace QFinance.Domain.Pagination.Filter;

public class PaginationFilter
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public string? OrderBy { get; set; }
    public string? Order { get; set; }
    public string? Filters { get; set; }
    public PaginationFilter()
    {
        PageNumber = 1;
        PageSize = 10;
        OrderBy = "Id";
        Order = "ASC";
    }
    public PaginationFilter(int pageNumber, int pageSize, string sortBy = null, string orderBy = null, string filters = null)
    {
        PageNumber = pageNumber < 1 ? 1 : pageNumber;
        PageSize = pageSize;
        Order = sortBy;
        OrderBy = orderBy;
        Filters = filters;
    }
}