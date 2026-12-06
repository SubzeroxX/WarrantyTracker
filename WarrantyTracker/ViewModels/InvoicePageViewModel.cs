using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using WarrantyTracker.Models;

namespace WarrantyTracker.ViewModels
{
    [QueryProperty(nameof(InvoiceCollection), "InvoiceCollection")]
    public partial class InvoicePageViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Document> invoiceCollection = new();
        [ObservableProperty]
        private Document selectedInvoice;
        [RelayCommand]
        public async Task OpenInvoice(Document invoice)
        {
            if (invoice == null)
                return;
            SelectedInvoice = null;
            OpenFileRequest request = new("Dokumentum megnyitása", new ReadOnlyFile(invoice.Location));
            await Launcher.Default.OpenAsync(request);
        }

        [RelayCommand]
        public async Task Back()
        {
            await Shell.Current.GoToAsync("..", true);
        }
    }
}
