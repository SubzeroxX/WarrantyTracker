using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Services
{
    internal interface IJoinService<TJoinEntity> where TJoinEntity : class
    {
        Task<TJoinEntity> LinkAsync(TJoinEntity entity);
        Task<bool> UnlinkAsync(TJoinEntity entity);
        Task<List<TJoinEntity>> GetAllAsync();
    }
}
