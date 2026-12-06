using WarrantyTracker.Models;
using WarrantyTracker.Pages;
using WarrantyTracker.ViewModels;
using WarrantyTracker.Converters;

namespace WarrantyTracker
{
    public partial class MainPage : ContentPage
    {
        MainPageViewModel viewModel;
        private bool hasLoaded;

        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = this.viewModel;
        }

        private async void OnContentPageLoaded(object sender, EventArgs e)
        {
            await viewModel.LoadAsync();
            hasLoaded = true;
        }

        protected override async void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);
            if (hasLoaded)
                await viewModel.RefreshAsync();
        }
    }
}
