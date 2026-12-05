using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    public interface IModel<T> where T : class
    {
        T GetCopy();
    }
}
