using System;
using System.Collections.Generic;
using System.Text;
using WarrantyTracker.Models;

namespace WarrantyTracker.Services
{
    internal class DocumentService : IService<Document>
    {
        private readonly IDatabaseExecutor _databaseExecutor;
        public DocumentService(IDatabaseExecutor databaseExecutor)
        {
            _databaseExecutor = databaseExecutor;
        }
        public Task<Document> CreateAsync(Document target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Document>();
                await db.InsertAsync(target);
                return target;
            });
        }
        public Task<bool> DeleteAsync(Document target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Document>();
                var result = await db.DeleteAsync(target);
                return result > 0;
            });
        }
        public Task<List<Document>> GetAllAsync()
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Document>();
                return await db.Table<Document>().ToListAsync();
            });
        }
        public Task<Document?> GetByIdAsync(int id)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Document>();
                return await db.Table<Document>().Where(d => d.Id == id).FirstOrDefaultAsync() ?? null;
            });
        }
        public Task<Document> UpdateAsync(Document target)
        {
            return _databaseExecutor.ExecuteAsync(async () =>
            {
                var db = await _databaseExecutor.GetConnectionAsync<Document>();
                await db.UpdateAsync(target);
                return target;
            });
        }
    }
}
