using System;
using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace WarrantyTracker.Models;

public partial class Category : ObservableObject
{
    [ObservableProperty]
    [property: PrimaryKey]
    [property: AutoIncrement]
    public partial int Id { get; set; }
    [ObservableProperty]
    public partial string Name { get; set; }
}
