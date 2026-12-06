using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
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
        }

        [ObservableProperty]
        Product editedProduct;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousImageCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextImageCommand))]
        [NotifyPropertyChangedFor(nameof(CurrentImageNumber))]
        private int currentImageIndex;
        public int CurrentImageNumber => CurrentImageIndex + 1;
        private bool CanGoPreviousImage() => DisplayProduct.Images is not null && CurrentImageIndex > 0;
        private bool CanGoNextImage() => DisplayProduct.Images is not null && CurrentImageIndex < DisplayProduct.Images.Count - 1;

        [ObservableProperty]
        private int imageCount;
        private readonly IService<Brand> _brandService;
        private readonly ProductService _productService;
        private readonly ProductImageService _productImageService;
        private readonly ProductDocumentService _productDocumentService;

        public DetailsPageViewModel(IService<Brand> brandService, ProductImageService productImageService, ProductService productService, ProductDocumentService productDocumentService )
        {
            _brandService = brandService;
            _productImageService = productImageService;
            _productService = productService;
            _productDocumentService = productDocumentService;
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
        public async Task Back()
        {
            await Shell.Current.GoToAsync("..");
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
