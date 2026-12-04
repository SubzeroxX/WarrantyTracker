using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class BrandService : IService<Brand>
    {
        private readonly IDatabaseExecutor _databaseExecutor;
        public BrandService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }
        public Task<Brand> CreateAsync(Brand target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Brand>();
                await db.InsertAsync(target);
                return target;
            });
        }

        public Task<bool> DeleteAsync(Brand target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Brand>();
                var result = await db.DeleteAsync(target);
                return result > 0;
            });
        }

        public Task<List<Brand>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Brand>();
                return await db.Table<Brand>().ToListAsync();
            });
        }

        public Task<Brand?> GetByIdAsync(int id)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Brand>();
                return await db.Table<Brand>().Where(b => b.Id == id).FirstOrDefaultAsync() ?? null;
            });
        }

        public Task<Brand> UpdateAsync(Brand target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Brand>();
                await db.UpdateAsync(target);
                return target;
            });
        }
    }
}
