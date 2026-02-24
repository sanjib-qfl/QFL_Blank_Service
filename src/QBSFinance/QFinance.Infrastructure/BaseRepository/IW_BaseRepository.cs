using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace QFinance.Infrastructure.BaseRepository
{
    public interface IW_BaseRepository<T>
    {
        Task CreateAsync(T entity);        
        T Creates(T entity);
        void Update(T entity);
        void UpdateLatest(T entity);
        Task UpdateRange(List<T> entryList);
        Task CreateListAsync(List<T> entity);
        Task Delete(T entity);
        Task DeleteRange(List<T> entryList);

        Task SoftDelete(T entity, string userName);

        //Task<IPagedList<T>> PaginateAsync(Expression<Func<T, bool>> expression, GeneralPaginationQuery paging = null);
        Task<int> SaveChangeAsync();
        int SaveChange();
    }
}
