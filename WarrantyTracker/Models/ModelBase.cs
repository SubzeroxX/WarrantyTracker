using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace WarrantyTracker.Models
{
    public abstract class ModelBase<T> : ObservableObject, IModel<T> where T : class
    {
        public T GetCopy()
        {
            var copies = new Dictionary<object, object>(ReferenceEqualityComparer.Instance);
            return (T)CloneValue(this, copies)!;
        }
        // It makes a deep copy of the object, handling circular references and preserving reference equality for shared objects.

        private static object? CloneValue(object? value, Dictionary<object, object> copies)
        {
            if (value is null)
                return null;

            Type type = value.GetType();
            if (type.IsValueType || value is string)
                return value;

            if (copies.TryGetValue(value, out object? existingCopy))
                return existingCopy;

            if (value is Array array)
            {
                var arrayCopy = (Array)array.Clone();
                copies.Add(value, arrayCopy);
                var indices = new int[array.Rank];
                for (int dimension = 0; dimension < array.Rank; dimension++)
                    indices[dimension] = array.GetLowerBound(dimension);

                for (long i = 0; i < array.LongLength; i++)
                {
                    arrayCopy.SetValue(CloneValue(array.GetValue(indices), copies), indices);
                    for (int dimension = indices.Length - 1; dimension >= 0; dimension--)
                    {
                        if (indices[dimension] < array.GetUpperBound(dimension))
                        {
                            indices[dimension]++;
                            break;
                        }

                        indices[dimension] = array.GetLowerBound(dimension);
                    }
                }

                return arrayCopy;
            }

            if (value is IDictionary dictionary)
            {
                var dictionaryCopy = (IDictionary)CreateInstance(type);
                copies.Add(value, dictionaryCopy);
                foreach (DictionaryEntry entry in dictionary)
                    dictionaryCopy.Add(CloneValue(entry.Key, copies), CloneValue(entry.Value, copies));
                return dictionaryCopy;
            }

            if (value is IList list)
            {
                var listCopy = (IList)CreateInstance(type);
                copies.Add(value, listCopy);
                foreach (object? item in list)
                    listCopy.Add(CloneValue(item, copies));
                return listCopy;
            }

            object objectCopy = CreateInstance(type);
            copies.Add(value, objectCopy);
            foreach (PropertyInfo property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0)
                    property.SetValue(objectCopy, CloneValue(property.GetValue(value), copies));
            }

            return objectCopy;
        }

        private static object CreateInstance(Type type)
        {
            return Activator.CreateInstance(type)
                ?? throw new InvalidOperationException($"Could not create an instance of {type.FullName} while cloning.");
        }
    }
}
