using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination;
using QFinance.Domain.Pagination.Helper;
using QFinance.Infrastructure.DBContext.ReadDB;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;


namespace QFinance.Infrastructure.BaseRepository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : AuditEntity
    {
        protected readonly ReadDbContext _context;

        public BaseRepository(ReadDbContext context)
        {
            _context = context;
        }

        public void Detach(T entity)
        {
            _context.Entry(entity).State = EntityState.Detached;
        }



        public Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return _context.Set<T>().FirstOrDefaultAsync(expression);
        }

        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> expression)
        {
            try
            {
                if (expression == null)
                {
                    return await _context.Set<T>().ToListAsync();
                }

                return await _context.Set<T>().Where(expression).ToListAsync();
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        public async Task<T> FindFirstOrDefaultAsync(Expression<Func<T, bool>> expression)
        {
            return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(expression);
        }


        public async Task<IQueryable<T>> QueryAll(Expression<Func<T, bool>> expression)
        {
            return expression != null
                ? _context.Set<T>().AsQueryable().Where(expression)
                : _context.Set<T>().AsQueryable()
                    .AsNoTracking();
        }

        public async Task<IQueryable<T>> ApplySorting<T>(IQueryable<T> query, string orderBy, string sortBy)
        {
            if (string.IsNullOrWhiteSpace(orderBy))
                orderBy = "Id";

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.Property(parameter, orderBy);
            var lambda = Expression.Lambda(property, parameter);

            string methodName = sortBy?.ToUpper() == "DESC" ? "OrderByDescending" : "OrderBy";

            var result = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName
                            && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), property.Type)
                .Invoke(null, new object[] { query, lambda });

            return (IQueryable<T>)result;
        }


        public async Task<Expression<Func<T, bool>>> GenerateLikeFilter(T entity, Dictionary<string, string> filterDict, string[] allowedFilters)
        {
            var expr = PredicateBuilder.True<T>();
            foreach (var filter in filterDict)
            {
                if (!allowedFilters.Contains(filter.Key.ToLower()))
                    continue;

                //var filterExpr = DynamicExpressionBuilder
                //    .BuildEqualsExpression<BankEntity>(filter.Key, filter.Value);

                var filterExpr = DynamicExpressionBuilder
                    .BuildSqlLikeExpression<T>(filter.Key, filter.Value);

                expr = expr.And(filterExpr);
            }
            return expr;
        }


        public async Task<Expression<Func<T, bool>>> GenerateNestedLikeFilter(T entity, Dictionary<string, string> filterDict, HashSet<string> allowedFilters)
        {
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression body = Expression.Constant(true);

            if (filterDict != null)
            {
                foreach (var filter in filterDict)
                {
                    if (!allowedFilters.Contains(filter.Key))
                        continue;

                    var filterExpr = DynamicExpressionBuilder
                        .BuildNestedSqlLikeExpression<T>(
                            parameter,
                            filter.Key,
                            filter.Value
                        );

                    body = Expression.AndAlso(body, filterExpr);
                }
            }
            var expr = Expression.Lambda<Func<T, bool>>(body, parameter);
            return expr;
        }

    }
}
