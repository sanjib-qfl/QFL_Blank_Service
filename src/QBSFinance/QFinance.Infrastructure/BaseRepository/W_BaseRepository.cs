using Microsoft.EntityFrameworkCore;
using QFinance.Domain.Entities;
using QFinance.Domain.Pagination;
using QFinance.Infrastructure.Data;
using QFinance.Infrastructure.DBContext.WriteDB;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;


namespace QFinance.Infrastructure.BaseRepository
{
    public class W_BaseRepository<T> : IW_BaseRepository<T> where T : AuditEntity
    {
        protected readonly WriteDBContext _context;

        public W_BaseRepository(WriteDBContext context)
        {
            _context = context;
        }

        public void Detach(T entity)
        {
            _context.Entry(entity).State = EntityState.Detached;
        }

        public virtual async Task CreateAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            //await SaveChangeAsync();
        }
        public T Creates(T entity)
        {
            _context.Add(entity);
            SaveChange();
            return entity;
        }

        public virtual async Task CreateListAsync(List<T> entity)
        {
            await _context.Set<T>().AddRangeAsync(entity);
            //await SaveChangeAsync();
        }
        

        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            //SaveChange();
        }


        public virtual async Task UpdateRange(List<T> entryList)
        {
            _context.Set<T>().UpdateRange(entryList);
            //SaveChange();
        }

        public virtual void UpdateLatest(T entity)
        {
            _context.Set<T>().Update(entity);
            //SaveChange();
        }

       
        public virtual async Task Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            //SaveChange();
        }

        public async Task DeleteRange(List<T> entryList)
        {
            _context.Set<T>().RemoveRange(entryList);
            //SaveChange();
        }

        public async Task<int> SaveChangeAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public int SaveChange()
        {
            return _context.SaveChanges();
        }


        public Task SoftDelete(T entity, string userName)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;
            entity.DeletedBy = userName; // replace with logged-in user

            _context.Set<T>().Update(entity);

            return Task.CompletedTask;
        }
    }
}
