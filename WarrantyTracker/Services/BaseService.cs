using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Services
{
    internal abstract class BaseService<TEntity> : IService<TEntity> where TEntity : class, new()
    {
        protected readonly IDatabaseExecutor _databaseExecutor;
        protected BaseService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }

        public virtual Task<TEntity> CreateAsync(TEntity target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                await db.InsertAsync(target);
                return target;
            });
        }

        public virtual Task<bool> DeleteAsync(TEntity target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                var result = await db.DeleteAsync(target);
                return result > 0;
            });
        }

        public virtual Task<TEntity> UpdateAsync(TEntity target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                await db.UpdateAsync(target);
                return target;
            });
        }

        public virtual Task<TEntity?> GetByIdAsync(int id)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                return await db.FindAsync<TEntity>(id);
            });
        }

        public virtual Task<List<TEntity>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TEntity>();
                return await db.Table<TEntity>().ToListAsync();
            });
        }
    }
}
