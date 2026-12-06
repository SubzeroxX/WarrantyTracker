using System;
using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;

namespace WarrantyTracker.Models;

public partial class Document : ObservableObject
{
    [ObservableProperty]
    [property: PrimaryKey]
    [property: AutoIncrement]
    public partial int Id { get; set; }
    [ObservableProperty]
    public partial string Name { get; set; }
    [ObservableProperty]
    public partial string Location { get; set; }
    [Ignore]
    [ObservableProperty]
    public partial bool IsShareVisible { get; set; }
}
