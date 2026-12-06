using WarrantyTracker.ViewModels;

namespace WarrantyTracker.Pages;

public partial class InvoicePage : ContentPage
{
    InvoicePageViewModel viewModel;
	public InvoicePage(InvoicePageViewModel viewModel)
	{
		InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = this.viewModel;
    }
}
