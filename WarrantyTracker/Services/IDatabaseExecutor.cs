using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Services
{
    internal interface IDatabaseExecutor
    {
        Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> action);
        Task ExecuteAsync(Func<Task> action);
        Task<SQLiteAsyncConnection> GetConnectionAsync<TResult>();
    }
}
