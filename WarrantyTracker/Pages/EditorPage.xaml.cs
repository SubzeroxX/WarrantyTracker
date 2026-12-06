using WarrantyTracker.ViewModels;

namespace WarrantyTracker.Pages;

public partial class EditorPage : ContentPage
{
    EditorPageViewModel viewModel;
	public EditorPage(EditorPageViewModel viewModel)
	{
		InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = this.viewModel;
    }

    private async void OnContentPageLoaded(object sender, EventArgs e)
    {
        await viewModel.LoadAsync();
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
    }
}
