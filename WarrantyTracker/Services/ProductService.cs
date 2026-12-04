using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class ProductService : IService<Product>
    {
        private readonly IDatabaseExecutor _databaseExecutor;
        public ProductService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }
        public Task<Product> CreateAsync(Product target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Product>();
                await db.InsertAsync(target);
                return target;
            });
        }

        public Task<bool> DeleteAsync(Product target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Product>();
                var rowsAffected = await db.DeleteAsync(target);
                return rowsAffected > 0;
            });
        }

        public Task<List<Product>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Product>();
                return await db.Table<Product>().ToListAsync();
            });
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Product>();
                return await db.Table<Product>().Where(p => p.Id == id).FirstOrDefaultAsync()?? null;
            });
        }

        public Task<Product> UpdateAsync(Product target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Product>();
                await db.UpdateAsync(target);
                return target;
            });
        }
    }
}
