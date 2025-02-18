using DataStorage.Contexts;
using DataStorage.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DataStorage.Repositories
{
    public abstract class BaseRepository<TEntity>(DataContext context) : IRepository<TEntity> where TEntity : class
    {
        protected readonly DataContext _context = context;
        protected readonly DbSet<TEntity> _db = context.Set<TEntity>();
        public async Task<IEnumerable<TEntity>> GetAllWithIncludesAsync(params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _db;
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            return await query.ToListAsync();
        }

        public async Task AddAsync(TEntity entity)
        {
            await _context.Set<TEntity>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _db.ToListAsync();
        }

        public async Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await _db.FirstOrDefaultAsync(expression);
        }

        public async Task<IEnumerable<TEntity>> GetManyAsync(Expression<Func<TEntity, bool>> expression)
        {
            return await _db.Where(expression).ToListAsync();
        }

        public async Task UpdateAsync(TEntity entity)
        {
            _db.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(TEntity entity)
        {
            _db.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<T> ExecuteTransactionAsync<T>(Func<Task<T>> operations)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var result = await operations();
                await transaction.CommitAsync();
                return result;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task DeleteAsync(TEntity entity)
        {
            _db.Remove(entity);
            await _context.SaveChangesAsync();
        }
        public Task DeleteAsync(ProjectEntity project)
        {
            throw new NotImplementedException();
        }
    }
}
  
