using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Pagination;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace QFinance.Infrastructure.BaseRepository
{
    public interface IBaseRepository<T>
    {
        
        Task<List<T>> FindAsync(Expression<Func<T, bool>> expression);
        Task<IQueryable<T>> QueryAll(Expression<Func<T, bool>> expression = null);
        Task<IQueryable<T>> ApplySorting<T>(IQueryable<T> query, string orderBy, string sortBy);
        Task<T> FindFirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);

        Task<Expression<Func<T, bool>>> GenerateLikeFilter(T entity, Dictionary<string, string> filterDict, string[] allowedFilters);
        Task<Expression<Func<T, bool>>> GenerateNestedLikeFilter(T entity, Dictionary<string, string> filterDict, HashSet<string> allowedFilters);

    }
}
