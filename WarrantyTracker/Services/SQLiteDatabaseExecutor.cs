using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace WarrantyTracker.Services
{
    internal class SQLiteDatabaseExecutor : IDatabaseExecutor
    {
        private SQLiteAsyncConnection _database;
        private HashSet<Type> _initializedTypes = new HashSet<Type>();
        internal async Task<SQLiteAsyncConnection> EnsureInitializedAsync(IReadOnlyCollection<Type> types)
        {
            IEnumerable<Type> targets = types.Count > 0 ? types : ModelKeyHelper.GetAllModelTypes();
            if(_database is null)
            {
                var databasePath = Path.Combine(FileSystem.Current.AppDataDirectory, "warrantytracker.db");
                _database = new SQLiteAsyncConnection(databasePath);
            }

            foreach (var modelType in targets)
            {
                if(!_initializedTypes.Contains(modelType))
                {
                    await _database.CreateTableAsync(modelType);
                    _initializedTypes.Add(modelType);
                }
            }

            return _database;
        }
        public Task<SQLiteAsyncConnection> GetConnectionAsync<TResult>() => EnsureInitializedAsync(ModelKeyHelper.ResolveModelTypes<TResult>());
        public Task<SQLiteAsyncConnection> GetConnectionAsync() => EnsureInitializedAsync([]);
        public async Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> action)
        {
            IReadOnlyCollection<Type> modelTypes = ModelKeyHelper.ResolveModelTypes<TResult>();
            await EnsureInitializedAsync(modelTypes);
            return await action();
        }
        public async Task ExecuteAsync(Func<Task> action)
        {
            await EnsureInitializedAsync([]);
            await action();
        }
    }
}
