using WarrantyTracker.Models;
using WarrantyTracker.Services;

namespace WarrantyTracker.Data;

public sealed class DatabaseSeeder
{
    private static readonly string[] DefaultBrands =
    [
        "Parkside",
        "Bosch",
        "Makita",
        "DeWalt",
        "Milwaukee",
        "Einhell",
        "Ryobi",
        "Metabo"
    ];

    private static readonly string[] DefaultCategories =
    [
        "Elektromos kéziszerszámok",
        "Kerti gépek",
        "Kézi szerszámok",
        "Tartozékok"
    ];

    private static readonly WarrantyType[] DefaultWarrantyTypes =
    [
        new() { Name = "év", TypeInDays = 365 },
        new() { Name = "hónap", TypeInDays = 30 },
        new() { Name = "nap", TypeInDays = 1 }
    ];

    private readonly IDatabaseExecutor _databaseExecutor;
    private readonly SemaphoreSlim _seedLock = new(1, 1);

    public DatabaseSeeder(IDatabaseExecutor databaseExecutor)
    {
        _databaseExecutor = databaseExecutor;
    }

    public async Task SeedAsync()
    {
        await _seedLock.WaitAsync();
        try
        {
            await SeedBrandsAsync();
            await SeedCategoriesAsync();
            await SeedWarrantyTypesAsync();
            await SeedSampleProductAsync();
        }
        finally
        {
            _seedLock.Release();
        }
    }

    private async Task SeedBrandsAsync()
    {
        var database = await _databaseExecutor.GetConnectionAsync<Brand>();
        var existingNames = (await database.Table<Brand>().ToListAsync())
            .Select(brand => brand.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (string name in DefaultBrands)
        {
            if (existingNames.Add(name))
                await database.InsertAsync(new Brand { Name = name });
        }
    }

    private async Task SeedCategoriesAsync()
    {
        var database = await _databaseExecutor.GetConnectionAsync<Category>();
        var existingNames = (await database.Table<Category>().ToListAsync())
            .Select(category => category.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (string name in DefaultCategories)
        {
            if (existingNames.Add(name))
                await database.InsertAsync(new Category { Name = name });
        }
    }

    private async Task SeedWarrantyTypesAsync()
    {
        var database = await _databaseExecutor.GetConnectionAsync<WarrantyType>();
        var existingTypes = await database.Table<WarrantyType>().ToListAsync();
        var existingNames = existingTypes
            .Select(warrantyType => warrantyType.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (WarrantyType warrantyType in DefaultWarrantyTypes)
        {
            if (existingNames.Add(warrantyType.Name))
                await database.InsertAsync(new WarrantyType
                {
                    Name = warrantyType.Name,
                    TypeInDays = warrantyType.TypeInDays
                });
        }
    }

    private async Task SeedSampleProductAsync()
    {
        var database = await _databaseExecutor.GetConnectionAsync<Product>();
        if (await database.Table<Product>().CountAsync() > 0)
            return;

        var brands = await database.Table<Brand>().ToListAsync();
        var categories = await database.Table<Category>().ToListAsync();
        var warrantyTypes = await database.Table<WarrantyType>().ToListAsync();
        Brand brand = brands.First(item => string.Equals(item.Name, "Parkside", StringComparison.OrdinalIgnoreCase));
        Category category = categories.First(item => string.Equals(item.Name, "Elektromos kéziszerszámok", StringComparison.OrdinalIgnoreCase));
        WarrantyType warrantyType = warrantyTypes.First(item => string.Equals(item.Name, "év", StringComparison.OrdinalIgnoreCase));

        await database.InsertAsync(new Product
        {
            Name = "Akkumulátoros csavarozó (minta)",
            BrandId = brand.Id,
            CategoryId = category.Id,
            Latitude = 47.4958266f,
            Longitude = 19.0508887f,
            ShopName = "Minta bolt",
            ShopAddress = "Budapest, Váci utca 1.",
            DateOfPurchase = DateTime.Today.AddMonths(-2),
            Note = "2 Ah-s akkumulátorral és fúrófej-készlettel.",
            WarrantyAmount = 3,
            WarrantyTypeId = warrantyType.Id
        });
    }
}
