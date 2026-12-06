using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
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
        public ObservableCollection<string> BrandNames { get; set; }
        public ObservableCollection<string> CategoryNames { get; set; }
        public ObservableCollection<string> WarrantyTypes { get; set; }
        private bool CanRemoveDocument(Document document) => document != null && DraftProduct?.Documents != null && DraftProduct.Documents.Contains(document);

        [ObservableProperty]
        private string selectedWarrantyTypeName;
        [ObservableProperty]
        DateOnly todaysDate = DateOnly.FromDateTime(DateTime.Today);

        private List<Brand> brands;
        private List<Category> categories;
        private List<WarrantyType> warrantyTypes;
        private readonly IService<Brand> _brandService;
        private readonly IService<Category> _categoryService;
        private readonly IService<WarrantyType> _warrantyTypeService;
        public EditorPageViewModel(IService<Brand> brandService, IService<Category> categoryService, IService<WarrantyType> warrantyTypeService)
        {
            _brandService = brandService;
            _categoryService = categoryService;
            _warrantyTypeService = warrantyTypeService;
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

            DraftProduct = EditProduct?.GetCopy() ??
                new Product()
                {
                    DateOfPurchase = DateTime.Now,
                    Note = "nincs",
                }.GetCopy();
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
