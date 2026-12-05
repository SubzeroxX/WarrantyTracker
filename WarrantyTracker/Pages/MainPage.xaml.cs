using WarrantyTracker.Models;
using WarrantyTracker.Pages;
using WarrantyTracker.ViewModels;
using WarrantyTracker.Converters;

namespace WarrantyTracker
{
    public partial class MainPage : ContentPage
    {
        MainPageViewModel viewModel;
        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = this.viewModel;
        }

        private async void OnContentPageLoaded(object sender, EventArgs e)
        {
            await viewModel.LoadAsync();
        }
    }
}
