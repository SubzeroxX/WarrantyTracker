using WarrantyTracker.Pages;

namespace WarrantyTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(DetailsPage), typeof(DetailsPage));
            Routing.RegisterRoute(nameof(EditorPage), typeof(EditorPage));
            Routing.RegisterRoute(nameof(InvoicePage), typeof(InvoicePage));
        }
    }
}
