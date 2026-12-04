using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class CategoryService : IService<Category>
    {
        private readonly IDatabaseExecutor _databaseExecutor;
        public CategoryService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }

        public Task<Category> CreateAsync(Category target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Category>();
                await db.InsertAsync(target);
                return target;
            });
        }

        public Task<bool> DeleteAsync(Category target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Category>();
                var result = await db.DeleteAsync(target);
                return result > 0;
            });
        }

        public Task<List<Category>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Category>();
                return await db.Table<Category>().ToListAsync();
            });
        }

        public Task<Category?> GetByIdAsync(int id)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Category>();
                return await db.Table<Category>().Where(c => c.Id == id).FirstOrDefaultAsync() ?? null;
            });
        }

        public Task<Category> UpdateAsync(Category target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Category>();
                await db.UpdateAsync(target);
                return target;
            });
        }
    }
}
