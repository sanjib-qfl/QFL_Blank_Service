using Microsoft.EntityFrameworkCore;
using QFinance.Infrastructure.Pagination;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace QFinance.Infrastructure.BaseRepository
{
    public interface IBaseRepository<T>
    {
        Task CreateAsync(T entity);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> expression);
        IQueryable<T> QueryAll(Expression<Func<T, bool>> expression = null);
        Task<T> FindFirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression);
        T Creates(T entity);
        void Update(T entity);
        void UpdateLatest(T entity);
        Task UpdateRange(List<T> entryList);
        Task CreateListAsync(List<T> entity);
        Task Delete(T entity);
        Task DeleteRange(List<T> entryList);
        Task<IPagedList<T>> PaginateAsync(Expression<Func<T, bool>> expression, GeneralPaginationQuery paging = null);
        Task<int> SaveChangeAsync();
        int SaveChange();
    }
}
