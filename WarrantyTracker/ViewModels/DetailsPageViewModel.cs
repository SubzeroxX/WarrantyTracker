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
    public partial class DetailsPageViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousImageCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextImageCommand))]
        private Product displayProduct;
        partial void OnDisplayProductChanged(Product value)
        {
            PreviousImageCommand.NotifyCanExecuteChanged();
            NextImageCommand.NotifyCanExecuteChanged();
        }
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousImageCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextImageCommand))]
        private int currentImageIndex = 0;
        private bool CanGoPreviousImage() => DisplayProduct.Images is not null && DisplayProduct.Images.Count > 0 && CurrentImageIndex > 0;
        private bool CanGoNextImage() => DisplayProduct.Images is not null && DisplayProduct.Images.Count > 0 && CurrentImageIndex < DisplayProduct.Images.Count - 1;

        private readonly IService<Brand> _brandService;
        private readonly ProductImageService _productImageService;

        public DetailsPageViewModel(IService<Brand> brandService, ProductImageService productImageService)
        {
            _brandService = brandService;
            _productImageService = productImageService;
        }

        public async Task LoadAsync()
        {
            Brand? brandName = await _brandService.GetByIdAsync(DisplayProduct.BrandId);
            DisplayProduct.BrandName = brandName?.Name ?? "Unknown";
            DisplayProduct.Images = await _productImageService.GetImagesByProductIdAsync(DisplayProduct.Id);

            PreviousImageCommand.NotifyCanExecuteChanged();
            NextImageCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanGoPreviousImage))]
        public async Task PreviousImage()
        {
            CurrentImageIndex = (CurrentImageIndex - 1 + DisplayProduct.Images.Count) % DisplayProduct.Images.Count;
        }

        [RelayCommand(CanExecute = nameof(CanGoNextImage))]
        public async Task NextImage()
        {
            CurrentImageIndex = (CurrentImageIndex + 1) % DisplayProduct.Images.Count;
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
