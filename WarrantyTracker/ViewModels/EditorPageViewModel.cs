using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using WarrantyTracker.Models;
using WarrantyTracker.Pages;
using WarrantyTracker.Services;

namespace WarrantyTracker.ViewModels
{
    [QueryProperty(nameof(EditProduct), "EditProduct")]
    public partial class EditorPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private Product editProduct;
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RemoveDocumentCommand))]
        private Product draftProduct = new();

        [ObservableProperty]
        private string windowTitle;
        [ObservableProperty]
        private string shopNameInput = string.Empty;
        [ObservableProperty]
        private string shopAddressInput = string.Empty;
        [ObservableProperty]
        private ObservableCollection<ShopPlaceSuggestion> placeSuggestions = new();
        [ObservableProperty]
        private string placeSearchMessage = string.Empty;
        [ObservableProperty]
        private bool isPlaceSearchVisible;
        [ObservableProperty]
        private string selectedWarrantyTypeName;
        public ObservableCollection<string> BrandNames { get; set; }
        public ObservableCollection<string> CategoryNames { get; set; }
        public ObservableCollection<string> WarrantyTypes { get; set; }
        private bool CanRemoveDocument(Document document) => document != null && DraftProduct?.Documents != null && DraftProduct.Documents.Contains(document);

        [ObservableProperty]
        DateOnly todaysDate = DateOnly.FromDateTime(DateTime.Today);

        private List<Brand> brands;
        private List<Category> categories;
        private List<WarrantyType> warrantyTypes;
        private bool noInternet = false;
        private readonly IService<Brand> _brandService;
        private readonly IService<Category> _categoryService;
        private readonly IService<WarrantyType> _warrantyTypeService;
        private readonly IShopPlaceService _shopPlaceService;
        private CancellationTokenSource? _placeSearchCancellation;
        private bool _isApplyingPlaceSelection;
        public EditorPageViewModel(IService<Brand> brandService, IService<Category> categoryService, IService<WarrantyType> warrantyTypeService, IShopPlaceService shopPlaceService)
        {
            _brandService = brandService;
            _categoryService = categoryService;
            _warrantyTypeService = warrantyTypeService;
            _shopPlaceService = shopPlaceService;
            BrandNames = new();
            CategoryNames = new();
            WarrantyTypes = new();
        }
        public async Task LoadAsync()
        {
            brands = await _brandService.GetAllAsync();
            brands.Select(b => b.Name).ToList().ForEach(BrandNames.Add);
            WindowTitle = EditProduct != null ? "Termék szerkesztése" : "Új termék hozzáadása";
            categories = await _categoryService.GetAllAsync();
            categories.Select(c => c.Name).ToList().ForEach(CategoryNames.Add);
            warrantyTypes = await _warrantyTypeService.GetAllAsync();
            warrantyTypes.Select(w => w.Name).ToList().ForEach(WarrantyTypes.Add);
            noInternet = Connectivity.Current.NetworkAccess != NetworkAccess.Internet;

            DraftProduct = EditProduct?.GetCopy() ??
                new Product()
                {
                    DateOfPurchase = DateTime.Now,
                    Note = "",
                    WarrantyTypeId = warrantyTypes.FirstOrDefault()?.Id ?? 0,
                    WarrantyTypeName = warrantyTypes.FirstOrDefault()?.Name ?? string.Empty
                }.GetCopy();

            _isApplyingPlaceSelection = true;
            try
            {
                ShopNameInput = DraftProduct.ShopName ?? string.Empty;
                ShopAddressInput = DraftProduct.ShopAddress ?? string.Empty;
            }
            finally
            {
                _isApplyingPlaceSelection = false;
            }

            Connectivity.Current.ConnectivityChanged += (sender, e) =>
            {
                noInternet = e.NetworkAccess != NetworkAccess.Internet;
            };
        }
        partial async void OnShopNameInputChanged(string value)
        {
            DraftProduct.ShopName = value;
            if (_isApplyingPlaceSelection || noInternet)
                return;
            await SearchPlacesAsync();
        }

        partial async void OnShopAddressInputChanged(string value)
        {
            DraftProduct.ShopAddress = value;
            if (_isApplyingPlaceSelection || noInternet)
                return;
            await SearchPlacesAsync();
        }
        partial async void OnSelectedWarrantyTypeNameChanged(string value)
        {
            if(value is null)
                return;
            DraftProduct.WarrantyTypeId = warrantyTypes.FirstOrDefault(w => w.Name == value)?.Id ?? 0;
        }
        private async Task SearchPlacesAsync()
        {
            _placeSearchCancellation?.Cancel();
            var cancellation = new CancellationTokenSource();
            _placeSearchCancellation = cancellation;
            IsPlaceSearchVisible = false;
            PlaceSearchMessage = string.Empty;

            string query = string.Join(" ", new[] { DraftProduct.ShopName, DraftProduct.ShopAddress }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
            if (string.IsNullOrWhiteSpace(query))
            {
                PlaceSuggestions.Clear();
                _placeSearchCancellation = null;
                cancellation.Dispose();
                return;
            }

            try
            {
                await Task.Delay(500, cancellation.Token);
                PlaceSuggestions.Clear();
                IReadOnlyList<ShopPlaceSuggestion> results = await _shopPlaceService.SearchAsync(query, cancellation.Token);
                if (_placeSearchCancellation != cancellation)
                    return;

                foreach (ShopPlaceSuggestion result in results)
                    PlaceSuggestions.Add(result);
                IsPlaceSearchVisible = PlaceSuggestions.Count > 0;
                if (PlaceSuggestions.Count == 0)
                    PlaceSearchMessage = "Nem található üzlet.";
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (WebException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (HttpRequestException) when (cancellation.IsCancellationRequested)
            {
            }
            catch (HttpRequestException)
            {
                if (_placeSearchCancellation == cancellation)
                    PlaceSearchMessage = "Az OpenStreetMap keresés nem érhető el. Ellenőrizd az internetkapcsolatot.";
            }
            catch (JsonException)
            {
                if (_placeSearchCancellation == cancellation)
                    PlaceSearchMessage = "Az OpenStreetMap válasza nem olvasható.";
            }
            finally
            {
                if (_placeSearchCancellation == cancellation)
                    _placeSearchCancellation = null;
                cancellation.Dispose();
            }
        }

        [RelayCommand]
        private void SelectShopPlace(ShopPlaceSuggestion? suggestion)
        {
            if (suggestion is null)
                return;

            _placeSearchCancellation?.Cancel();
            _isApplyingPlaceSelection = true;
            try
            {
                ShopNameInput = suggestion.Name;
                ShopAddressInput = suggestion.Address;
                DraftProduct.Latitude = suggestion.Latitude;
                DraftProduct.Longitude = suggestion.Longitude;
                PlaceSuggestions.Clear();
                PlaceSearchMessage = string.Empty;
                IsPlaceSearchVisible = false;
            }
            finally
            {
                _isApplyingPlaceSelection = false;
            }
        }

        [RelayCommand]
        public async Task AddCategory()
        {
            string name = await Shell.Current.DisplayPromptAsync("Új kategória", "Add meg az új kategória nevét",
                accept: "Hozzáad", cancel: "Mégse", placeholder: "Új kategória neve...");
            string trimmedName = name?.Trim()?? "";

            bool alreadyExists = CategoryNames.Any(c =>
                string.Equals(c, trimmedName, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(trimmedName))
                return;

            if (!alreadyExists)
            {
                CategoryNames.Add(trimmedName);
            }

            //await _categoryService.CreateAsync(new Category { Name = name });
            DraftProduct.CategoryName = trimmedName;
        }

        [RelayCommand]
        public async Task AddBrand()
        {
            string name = await Shell.Current.DisplayPromptAsync("Új márka", "Add meg az új márka nevét",
                accept: "Hozzáad", cancel: "Mégse", placeholder: "Új márka neve...");
            string trimmedName = name?.Trim() ?? "";

            bool alreadyExists = BrandNames.Any(b =>
                string.Equals(b, trimmedName, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(trimmedName))
                return;

            if (!alreadyExists)
            {
                BrandNames.Add(trimmedName);
            }

            //await _categoryService.CreateAsync(new Category { Name = name });
            DraftProduct.BrandName = trimmedName;
        }

        [RelayCommand]
        public async Task AddImage()
        {
            FileResult? result = await MediaPicker.Default.PickPhotoAsync();
            if (result != null)
            {
                await SaveImageAsync(result);
            }
        }

        [RelayCommand]
        public void RemoveImage(Models.Image image)
        {
            if (image == null || DraftProduct?.Images == null)
                return;
            DraftProduct.Images.Remove(image);
        }

        private async Task SaveImageAsync(FileResult image)
        {
            if(image == null)
                return;

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string localPath = Path.Combine(FileSystem.AppDataDirectory, $"{timestamp}_{image.FileName}");
            using Stream stream = await image.OpenReadAsync();
            using FileStream fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write);

            await stream.CopyToAsync(fileStream);

            DraftProduct.Images.Add(new Models.Image { FilePath = localPath });
        }

        [RelayCommand]
        public async Task AddDocument(Document? document)
        {
            if (document is null)
                return;
            FileResult? result = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    [DevicePlatform.Android] = ["application/pdf", "image/*"],
                    [DevicePlatform.iOS] = ["com.adobe.pdf", "public.image"],
                    [DevicePlatform.MacCatalyst] = ["com.adobe.pdf", "public.image"],
                    [DevicePlatform.WinUI] = [".pdf", ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tif", ".tiff", ".heic"]
                }),
                PickerTitle = "Válassz dokumentumot vagy képet"
            });
            if (result != null)
            {
                await SaveDocumentAsync(result, document);
            }
        }

        private async Task SaveDocumentAsync(FileResult bill, Document document)
        {
            if (bill == null)
                return;
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string localPath = Path.Combine(FileSystem.AppDataDirectory, $"{timestamp}_{bill.FileName}");
            using Stream stream = await bill.OpenReadAsync();
            using FileStream fileStream = new FileStream(localPath, FileMode.Create, FileAccess.Write);
            await stream.CopyToAsync(fileStream);
            document.Location = localPath;
            //before hitting save PAIR the FilePath with its names
        }

        [RelayCommand]
        public async Task AddEmptyDocument()
        {
            DraftProduct.Documents.Add(new());
            
        }

        [RelayCommand(CanExecute = nameof(CanRemoveDocument))]
        public async Task RemoveDocument(Document document)
        {
            if (document == null || DraftProduct?.Documents == null)
                return;
            DraftProduct.Documents.Remove(document);
        }

        [RelayCommand]
        public async Task Back()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task Save()
        {
            if (DraftProduct == null)
                return;

            ShellNavigationQueryParameters parameters = new ShellNavigationQueryParameters
            {
                { "EditedProduct", DraftProduct }
            };

            if (EditProduct is null)
                await Shell.Current.GoToAsync("///MainPage", parameters);
            else
                await Shell.Current.GoToAsync("..", parameters);
        }
    }
}
