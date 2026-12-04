using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Services
{
    internal abstract class BaseJoinService<TJoinEntity> : IJoinService<TJoinEntity> where TJoinEntity : class, new()
    {
        protected readonly IDatabaseExecutor _databaseExecutor;
        public BaseJoinService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }

        public Task<List<TJoinEntity>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                return await db.Table<TJoinEntity>().ToListAsync();
            });
        }

        public Task<TJoinEntity> LinkAsync(TJoinEntity entity)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                await db.InsertAsync(entity);
                return entity;
            });
        }

        public Task<bool> UnlinkAsync(TJoinEntity entity)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<TJoinEntity>();
                var result = await db.DeleteAsync(entity);
                return result > 0;
            });
        }
    }
}
