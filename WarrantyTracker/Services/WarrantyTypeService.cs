using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class WarrantyTypeService : IService<WarrantyType>
    {
        private readonly IDatabaseExecutor _databaseExecutor;
        public WarrantyTypeService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }
        public Task<WarrantyType> CreateAsync(WarrantyType target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<WarrantyType>();
                await db.InsertAsync(target);
                return target;
            });
        }
        public Task<bool> DeleteAsync(WarrantyType target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<WarrantyType>();
                var result = await db.DeleteAsync(target);
                return result > 0;
            });
        }
        public Task<List<WarrantyType>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<WarrantyType>();
                return await db.Table<WarrantyType>().ToListAsync();
            });
        }
        public Task<WarrantyType?> GetByIdAsync(int id)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<WarrantyType>();
                return await db.Table<WarrantyType>().Where(wt => wt.Id == id).FirstOrDefaultAsync() ?? null;
            });
        }
        public Task<WarrantyType> UpdateAsync(WarrantyType target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<WarrantyType>();
                await db.UpdateAsync(target);
                return target;
            });
        }
    }
}
