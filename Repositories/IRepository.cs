using DataStorage.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DataStorage.Repositories
{
    public interface IRepository<TEntity> where TEntity : class
    {
        Task AddAsync(TEntity entity);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> expression);
        Task<IEnumerable<TEntity>> GetManyAsync(Expression<Func<TEntity, bool>> expression);
        Task UpdateAsync(TEntity entity);
        Task RemoveAsync(TEntity entity);
        Task DeleteAsync(ProjectEntity project);
    }
}
