using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Admin
{
    public partial class ConcessionListPage : ContentPage
    {
        private DatabaseService _database;
        private ObservableCollection<ConcessionViewModel> _concessions;

        public ConcessionListPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessions = new ObservableCollection<ConcessionViewModel>();
            ConcessionCollectionView.ItemsSource = _concessions;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadConcessions();
        }

        private async Task LoadConcessions()
        {
            var concessionaires = await _database.GetAllConcessionairesAsync();
            _concessions.Clear();

            foreach (var concessionaire in concessionaires)
            {
                _concessions.Add(new ConcessionViewModel
                {
                    Id = concessionaire.Id,
                    ConcessionName = concessionaire.ConcessionName,
                    StoreName = concessionaire.StoreName,
                    IsActive = concessionaire.IsActive,
                    StatusText = concessionaire.IsActive ? "Active" : "Inactive",
                    StatusIcon = "",
                    StatusColor = concessionaire.IsActive ? Color.FromArgb("#4CAF50") : Color.FromArgb("#FF9800")
                });
            }
        }

        private async void OnEditNameTapped(object sender, EventArgs e)
        {
            // Handle multiple sender types for flexibility
            var border = sender as Border;
            var frame = sender as Frame;
            var label = sender as Label;
            
            var concession = (border?.BindingContext ?? frame?.BindingContext ?? label?.BindingContext) as ConcessionViewModel;

            if (concession == null) return;

            string newName = await DisplayPromptAsync(
                "Edit Concessionaire Name",
                "Enter new name:",
                initialValue: concession.ConcessionName,
                maxLength: 50,
                keyboard: Keyboard.Text
            );

            if (!string.IsNullOrWhiteSpace(newName) && newName != concession.ConcessionName)
            {
                try
                {
                    var concessionaire = await _database.GetConcessionaireByIdAsync(concession.Id);
                    if (concessionaire != null)
                    {
                        concessionaire.ConcessionName = newName;
                        concessionaire.StoreName = newName; // Also update StoreName
                        await _database.SaveConcessionaireAsync(concessionaire);
                        
                        // Update the view model to reflect changes in the UI
                        concession.ConcessionName = newName;
                        concession.StoreName = newName;
                        
                        await DisplayAlert("Success", "Concessionaire name updated successfully!", "OK");
                    }
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Failed to update name: {ex.Message}", "OK");
                }
            }
        }

        private async void OnStatusTapped(object sender, EventArgs e)
        {
            // Handle both Border and Frame senders
            var border = sender as Border;
            var frame = sender as Frame;
            
            var concession = (border?.BindingContext ?? frame?.BindingContext) as ConcessionViewModel;

            if (concession == null) return;

            string action = await DisplayActionSheet(
                $"Change status for {concession.ConcessionName}",
                "Cancel",
                null,
                "Active",
                "Inactive"
            );

            if (action == "Active" || action == "Inactive")
            {
                bool newStatus = action == "Active";
                
                if (newStatus != concession.IsActive)
                {
                    try
                    {
                        var concessionaire = await _database.GetConcessionaireByIdAsync(concession.Id);
                        if (concessionaire != null)
                        {
                            concessionaire.IsActive = newStatus;
                            await _database.SaveConcessionaireAsync(concessionaire);
                            
                            concession.IsActive = newStatus;
                            concession.StatusText = newStatus ? "Active" : "Inactive";
                            concession.StatusColor = newStatus ? Color.FromArgb("#4CAF50") : Color.FromArgb("#FF9800");
                            
                            await DisplayAlert("Success", "Status updated successfully!", "OK");
                        }
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert("Error", $"Failed to update status: {ex.Message}", "OK");
                    }
                }
            }
        }

        private async void OnDeleteTapped(object sender, EventArgs e)
        {
            try
            {
                // Handle both Border and Frame senders
                var border = sender as Border;
                var frame = sender as Frame;
                
                var concession = (border?.BindingContext ?? frame?.BindingContext) as ConcessionViewModel;

                if (concession == null) return;

                // Show confirmation dialog
                bool confirm = await DisplayAlert(
                    "Delete Concessionaire",
                    $"Are you sure you want to delete '{concession.ConcessionName}'?\n\nThis action cannot be undone.",
                    "Delete",
                    "Cancel"
                );

                if (!confirm) return;

                // Delete from database
                var concessionaire = await _database.GetConcessionaireByIdAsync(concession.Id);
                if (concessionaire != null)
                {
                    await _database.DeleteConcessionaireAsync(concessionaire.Id);
                    
                    // Remove from collection
                    _concessions.Remove(concession);
                    
                    await DisplayAlert("Success", "Concessionaire deleted successfully!", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Concessionaire not found.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to delete concessionaire: {ex.Message}", "OK");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }

    public class ConcessionViewModel : BindableObject
    {
        private bool _isActive;
        private string _statusText;
        private string _statusIcon;
        private Color _statusColor;
        private string _concessionName;
        private string _storeName; // Add private field for StoreName

        public int Id { get; set; }
        
        public string ConcessionName
        {
            get => _concessionName;
            set
            {
                _concessionName = value;
                OnPropertyChanged();
            }
        }
        
        public string StoreName
        {
            get => _storeName;
            set
            {
                _storeName = value;
                OnPropertyChanged(); // Notify UI of change
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                OnPropertyChanged();
            }
        }

        public string StatusText
        {
            get => _statusText;
            set
            {
                _statusText = value;
                OnPropertyChanged();
            }
        }

        public string StatusIcon
        {
            get => _statusIcon;
            set
            {
                _statusIcon = value;
                OnPropertyChanged();
            }
        }

        public Color StatusColor
        {
            get => _statusColor;
            set
            {
                _statusColor = value;
                OnPropertyChanged();
            }
        }
    }
}
