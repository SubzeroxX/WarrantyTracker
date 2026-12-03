using WarrantyTracker.Models;
using WarrantyTracker.Pages;
using WarrantyTracker.ViewModels;

namespace WarrantyTracker
{
    public partial class MainPage : ContentPage
    {
        MainPageViewModel viewModel;
        public MainPage(MainPageViewModel viewModel)
        {
            InitializeComponent();
            this.viewModel = viewModel;
            BindingContext = viewModel;
        }

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            // Get the selected product
            var product = (Product)((TapGestureRecognizer)sender).BindingContext;
            // Navigate to the details page
            Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
            {
                { "Product", product }
            }); // Switch between views
        }
    }
}
