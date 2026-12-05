using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    public abstract class ModelBase<T> : ObservableObject, IModel<T> where T : class
    {
        public T GetCopy()
        {
            return (T)this.MemberwiseClone();
        }
    }
}
