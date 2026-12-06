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
        public async Task OpenInvoice(Document? invoice)
        {
            if (invoice != null)
                SelectedInvoice = invoice;
            if (SelectedInvoice == null)
                return;
            OpenFileRequest request = new("Dokumentum megnyitása", new ReadOnlyFile(SelectedInvoice.Location));
            await Launcher.Default.OpenAsync(request);
        }
        [RelayCommand]
        private void HideShare(Document? document)
        {
            if (document is not null)
                document.IsShareVisible = false;
        }
        [RelayCommand]
        private void ShowShare(Document? document)
        {
            if (document is not null)
                document.IsShareVisible = true;
        }
        [RelayCommand]
        private async Task ShareDocument(Document? document)
        {
            if (document is null)
                return;

            ShareFileRequest request = new("Dokumentum megosztása", new ShareFile(SelectedInvoice.Location));
            await Share.Default.RequestAsync(request);
        }

        [RelayCommand]
        public async Task Back()
        {
            await Shell.Current.GoToAsync("..", true);
        }
    }
}
