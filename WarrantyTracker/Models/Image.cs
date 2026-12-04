using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace WarrantyTracker.Models
{
    public partial class Image : ObservableObject
    {
        [ObservableProperty]
        [property: PrimaryKey]
        [property: AutoIncrement]
        public partial int Id { get; set; }
        [ObservableProperty]
        public partial string FilePath { get; set; }
    }
}
