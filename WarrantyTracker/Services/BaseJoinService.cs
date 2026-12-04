using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace WarrantyTracker.Services
{
    public abstract class BaseJoinService<TJoinEntity> : IJoinService<TJoinEntity> where TJoinEntity : class, new()
    {
        protected readonly IDatabaseExecutor _databaseExecutor;
        public BaseJoinService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }

        public async Task<List<TJoinEntity>> GetAllAsync()
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                return await db.Table<TJoinEntity>().ToListAsync();
            });
        }

        public async Task<TJoinEntity> LinkAsync(TJoinEntity entity)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                await db.InsertAsync(entity);
                return entity;
            });
        }

        public async Task<bool> UnlinkAsync(TJoinEntity entity)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                var result = await db.DeleteAsync(entity);
                return result > 0;
            });
        }

        public async Task<List<TJoinEntity>> GetAllByConditionAsync(Expression<Func<TJoinEntity, bool>> predicate)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                return await db.Table<TJoinEntity>().Where(predicate).ToListAsync();
            });
        }

        public async Task<TJoinEntity?> GetFirstByConditionAsync(Expression<Func<TJoinEntity, bool>> predicate)
        {
            return await _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                return await db.Table<TJoinEntity>().Where(predicate).FirstOrDefaultAsync();
            });
        }
    }
}
