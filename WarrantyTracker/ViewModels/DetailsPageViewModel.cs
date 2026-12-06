using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using WarrantyTracker.Models;
using WarrantyTracker.Pages;
using WarrantyTracker.Services;

namespace WarrantyTracker.ViewModels
{
    [QueryProperty(nameof(DisplayProduct), "DisplayProduct")]
    [QueryProperty(nameof(EditedProduct), "EditedProduct")]
    public partial class DetailsPageViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousImageCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextImageCommand))]
        private Product displayProduct = new();
        partial void OnDisplayProductChanged(Product value)
        {
            PreviousImageCommand.NotifyCanExecuteChanged();
            NextImageCommand.NotifyCanExecuteChanged();
            ImageCount = value?.Images?.Count ?? 0;
            allowCellularMapDisplay = false;
            HasMapLocation = HasCoordinates(value);
            UpdateMapVisibility(Connectivity.Current.NetworkAccess, Connectivity.Current.ConnectionProfiles);
        }

        [ObservableProperty]
        Product editedProduct;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousImageCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextImageCommand))]
        [NotifyPropertyChangedFor(nameof(CurrentImageNumber))]
        private int currentImageIndex;
        public int CurrentImageNumber => ImageCount == 0 ? 0 : CurrentImageIndex + 1;
        private bool CanGoPreviousImage() => DisplayProduct.Images is not null && CurrentImageIndex > 0;
        private bool CanGoNextImage() => DisplayProduct.Images is not null && CurrentImageIndex < DisplayProduct.Images.Count - 1;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CurrentImageNumber))]
        private int imageCount;
        private readonly IService<Brand> _brandService;
        private readonly ProductService _productService;
        private readonly ProductImageService _productImageService;
        private readonly ProductDocumentService _productDocumentService;
        [ObservableProperty]
        private bool isMapShown;
        [ObservableProperty]
        private bool hasMapLocation;
        [ObservableProperty]
        private UrlWebViewSource? mapSource;
        private bool allowCellularMapDisplay;

        public DetailsPageViewModel(IService<Brand> brandService, ProductImageService productImageService, ProductService productService, ProductDocumentService productDocumentService )
        {
            _brandService = brandService;
            _productImageService = productImageService;
            _productService = productService;
            _productDocumentService = productDocumentService;
            Connectivity.Current.ConnectivityChanged += (_, e) =>
                UpdateMapVisibility(e.NetworkAccess, e.ConnectionProfiles);
        }

        async partial void OnEditedProductChanged(Product value)
        {
            if(value is null)
                return;

            await _productService.UpdateAsync(value);
            DisplayProduct = value;
        }

        public async Task LoadAsync()
        {
            Brand? brandName = await _brandService.GetByIdAsync(DisplayProduct.BrandId);
            DisplayProduct.BrandName = brandName?.Name ?? "Unknown";
            List<Models.Image> images = await _productImageService.GetImagesByProductIdAsync(DisplayProduct.Id);
            DisplayProduct.Images.Clear();
            images.ForEach(DisplayProduct.Images.Add);

            List<Document> documents = await _productDocumentService.GetDocumentsByProductIdAsync(DisplayProduct.Id);
            DisplayProduct.Documents.Clear();
            documents.ForEach(DisplayProduct.Documents.Add);

            CurrentImageIndex = 0;
            ImageCount = DisplayProduct.Images.Count;
            PreviousImageCommand.NotifyCanExecuteChanged();
            NextImageCommand.NotifyCanExecuteChanged();

            UpdateMapVisibility(Connectivity.Current.NetworkAccess, Connectivity.Current.ConnectionProfiles);
        }

        [RelayCommand(CanExecute = nameof(CanGoPreviousImage))]
        public async Task PreviousImage()
        {
            CurrentImageIndex--;
        }

        [RelayCommand(CanExecute = nameof(CanGoNextImage))]
        public async Task NextImage()
        {
            CurrentImageIndex++;
        }
        [RelayCommand]
        public async Task Invoice()
        {
            if (DisplayProduct is null)
                return;

            List<Document> documents = await _productDocumentService.GetDocumentsByProductIdAsync(DisplayProduct.Id);
            DisplayProduct.Documents.Clear();
            documents.ForEach(DisplayProduct.Documents.Add);

            ShellNavigationQueryParameters navigationParameter = new()
            {
                { "InvoiceCollection", DisplayProduct.Documents }
            };
            await Shell.Current.GoToAsync(nameof(InvoicePage), navigationParameter);
        }

        [RelayCommand]
        public void ShowMap()
        {
            if (!HasMapLocation)
                return;

            allowCellularMapDisplay = true;
            UpdateMapVisibility(Connectivity.Current.NetworkAccess, Connectivity.Current.ConnectionProfiles);
        }

        [RelayCommand]
        public async Task MapClick()
        {
            if (!IsMapShown)
                return;

            string address = string.IsNullOrWhiteSpace(DisplayProduct.ShopAddress)
                ? DisplayProduct.ShopName
                : DisplayProduct.ShopAddress;
            await OpenMapInBrowser(address, DisplayProduct.Latitude, DisplayProduct.Longitude);
        }

        private void UpdateMapVisibility(NetworkAccess networkAccess, IEnumerable<ConnectionProfile> connectionProfiles)
        {
            bool hasInternet = networkAccess == NetworkAccess.Internet;
            bool hasWifi = connectionProfiles.Contains(ConnectionProfile.WiFi);
            bool shouldShowMap = HasMapLocation && hasInternet && (hasWifi || allowCellularMapDisplay);
            MapSource = shouldShowMap ? CreateMapSource(DisplayProduct) : null;
            IsMapShown = MapSource is not null;
        }

        private static bool HasCoordinates(Product? product) =>
            product is not null &&
            float.IsFinite(product.Latitude) &&
            float.IsFinite(product.Longitude) &&
            product.Latitude is >= -90 and <= 90 &&
            product.Longitude is >= -180 and <= 180 &&
            (product.Latitude != 0 || product.Longitude != 0);

        private static UrlWebViewSource? CreateMapSource(Product? product)
        {
            if (!HasCoordinates(product))
                return null;

            string latitude = product!.Latitude.ToString("F6", CultureInfo.InvariantCulture);
            string longitude = product.Longitude.ToString("F6", CultureInfo.InvariantCulture);
            string boundingBox = string.Join(",",
                (product.Longitude - 0.00137f).ToString("F6", CultureInfo.InvariantCulture),
                (product.Latitude - 0.00075f).ToString("F6", CultureInfo.InvariantCulture),
                (product.Longitude + 0.00137f).ToString("F6", CultureInfo.InvariantCulture),
                (product.Latitude + 0.00075f).ToString("F6", CultureInfo.InvariantCulture));
            string mapUrl = $"https://www.openstreetmap.org/export/embed.html?bbox={Uri.EscapeDataString(boundingBox)}&layer=mapnik&marker={latitude}%2C{longitude}";
            return new UrlWebViewSource { Url = mapUrl };
        }

        [RelayCommand]
        public async Task Back()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task FindNearestShop()
        {
            // 1. Check and request runtime permission
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            }

            if (status != PermissionStatus.Granted)
            {
                // Permission denied: fall back to a general name search without coordinates
                await Map.Default.TryOpenAsync(new Placemark { FeatureName = DisplayProduct.ShopName });
                return;
            }

            // 2. Get coordinates (try cached location first, then fresh GPS fix)
            Location? location = await Geolocation.Default.GetLastKnownLocationAsync();

            if (location == null)
            {
                var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                location = await Geolocation.Default.GetLocationAsync(request);
            }

            // 3. Launch map search with or without coordinates
            if (location != null)
            {
                await OpenMapInBrowser(DisplayProduct.ShopName, DisplayProduct.Latitude, DisplayProduct.Longitude);
            }
            else
            {
                await Map.Default.TryOpenAsync(new Placemark { FeatureName = DisplayProduct.ShopName });
            }
        }

        private async Task OpenMapInBrowser(string shopName, float latitude, float longitude)
        {
            string encodedQuery = Uri.EscapeDataString(shopName);
            string latStr = latitude.ToString("F6", CultureInfo.InvariantCulture);
            string lonStr = longitude.ToString("F6", CultureInfo.InvariantCulture);

            Uri mapUri;

#if ANDROID
            // Searches for 'query' centered around (lat, lon) and triggers the Android map chooser
            mapUri = new Uri($"geo:{latStr},{lonStr}?q={encodedQuery}");
#elif IOS || MACCATALYST
    // Opens Apple Maps searching for 'query' near (lat, lon)
    mapUri = new Uri($"http://maps.apple.com/?q={encodedQuery}&sll={latStr},{lonStr}");
#else
    // Windows / Desktop fallback
    mapUri = new Uri($"https://www.openstreetmap.org/search?query={encodedQuery}#map=15/{latStr}/{lonStr}");
#endif
            await Launcher.Default.OpenAsync(mapUri);
        }

        [RelayCommand]
        public async Task Edit(Product? product)
        {
            if (product is null)
                return;

            ShellNavigationQueryParameters navigationParameter = new()
            {
                { "EditProduct", product }
            };

            await Shell.Current.GoToAsync(nameof(EditorPage), navigationParameter);
        }

    }
}
