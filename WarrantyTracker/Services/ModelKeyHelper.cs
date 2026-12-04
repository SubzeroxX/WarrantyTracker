using SQLite;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace WarrantyTracker.Services
{
    internal class ModelKeyHelper
    {
        private static readonly Dictionary<Type, bool> _hasPrimaryKeyCache = new();
        internal static bool HasPrimaryKey(Type type)
        {
            if (!type.IsClass || type.IsAbstract)
                return false;

            if (_hasPrimaryKeyCache.TryGetValue(type, out bool hasKey))
                return hasKey;

            bool result = type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Any(p => p.GetCustomAttribute<PrimaryKeyAttribute>() != null);
            _hasPrimaryKeyCache[type] = result;
            return result;
        }

        internal static IEnumerable<Type> GetAllModelTypes() =>
            typeof(ModelKeyHelper).Assembly.GetTypes().Where(HasPrimaryKey);

        internal static IReadOnlyCollection<Type> ResolveModelTypes<TResult>()
        {
            Type resultType = typeof(TResult);
            if(HasPrimaryKey(resultType))
                return (Type[]) [resultType];

            if (resultType.IsGenericType)
            {
                Type[] matchedArgs = resultType.GetGenericArguments().Where(HasPrimaryKey).Distinct().ToArray();
                if(matchedArgs.Length > 0)
                {
                    return matchedArgs;
                }
            }

            return Array.Empty<Type>();
        }
    }
}
