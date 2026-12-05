using System;
using CommunityToolkit.Mvvm.ComponentModel;
using SQLite;
namespace WarrantyTracker.Models;

public partial class Product : ModelBase<Product>
{
    [ObservableProperty]
    [property: PrimaryKey]
    [property: AutoIncrement]
    public partial int Id { get; set; }
    [ObservableProperty]
    public partial string Name { get; set; }
    [ObservableProperty]
    public partial int BrandId { get; set; }
    [ObservableProperty]
    public partial int CategoryId { get; set; }
    [ObservableProperty]
    public partial float Latitude { get; set; }
    [ObservableProperty]
    public partial float Longitude { get; set; }
    [ObservableProperty]
    public partial string ShopAddress { get; set; }
    [ObservableProperty]
    public partial string ShopName { get; set; }
    [ObservableProperty]
    public partial DateTime DateOfPurchase { get; set; }
    [ObservableProperty]
    public partial string Note {get; set;}
    [ObservableProperty]
    public partial int WarrantyAmount { get; set; }
    [ObservableProperty]
    public partial int WarrantyTypeId { get; set; }

    [Ignore]
    [ObservableProperty]
    public partial string BrandName { get; set; }

    [Ignore]
    [ObservableProperty]
    public partial string CategoryName { get; set; }

    [Ignore]
    [ObservableProperty]
    public partial string FirstImage { get; set; }

    [Ignore]
    [ObservableProperty]
    public partial List<Image> Images { get; set; } = new();
    partial void OnImagesChanged(List<Image> value)
    {
        FirstImage = value?.Count > 0 ? value[0].FilePath : "";
        ImageCount = value?.Count ?? 0;
    }
    [Ignore]
    [ObservableProperty]
    public partial int ImageCount { get; set; } = 0;

    [Ignore]
    [ObservableProperty]
    public partial List<Document> Documents { get; set; }

    [Ignore]
    [ObservableProperty]
    public partial string WarrantyTypeName { get; set; }
}
