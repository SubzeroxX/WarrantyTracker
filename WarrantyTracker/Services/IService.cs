using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Services
{
    internal interface IService<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<T> CreateAsync(T target);
        Task<T> UpdateAsync(T target);
        Task<bool> DeleteAsync(T target);
    }
}
