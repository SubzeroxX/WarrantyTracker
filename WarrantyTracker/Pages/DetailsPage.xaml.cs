using WarrantyTracker.Models;
using WarrantyTracker.ViewModels;

namespace WarrantyTracker.Pages;
public partial class DetailsPage : ContentPage
{
    DetailsPageViewModel viewModel;
    public DetailsPage(DetailsPageViewModel viewModel)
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
