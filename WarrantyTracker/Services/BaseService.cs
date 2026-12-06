using SQLite;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace WarrantyTracker.Services
{
    public abstract class BaseService<TEntity> : IService<TEntity> where TEntity : class, new()
    {
        protected readonly IDatabaseExecutor _databaseExecutor;
        protected BaseService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }

        public virtual async Task<TEntity> CreateAsync(TEntity target)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                await db.InsertAsync(target);
                return target;
            });
        }

        public virtual async Task<bool> DeleteAsync(TEntity target)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                var result = await db.DeleteAsync(target);
                return result > 0;
            });
        }

        public virtual async Task<TEntity> UpdateAsync(TEntity target)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                await db.UpdateAsync(target);
                return target;
            });
        }

        public virtual async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                return await db.FindAsync<TEntity>(id);
            });
        }

        public virtual async Task<List<TEntity>> GetAllAsync()
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                return await db.Table<TEntity>().ToListAsync();
            });
        }

        public virtual async Task<List<TEntity>> GetAllByCondition(Expression<Func<TEntity, bool>> predicate)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                return await db.Table<TEntity>().Where(predicate).ToListAsync();
            });
        }
    }
}
