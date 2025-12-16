using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Admin
{
    public partial class AddConcessionPage : ContentPage
    {
        private DatabaseService _database;

        public AddConcessionPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ConcessionNameEntry.Text))
            {
                await DisplayAlert("Error", "Please enter a concession name", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(TempPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter a temporary password", "OK");
                return;
            }

            var concessionaire = new ConcessionaireModel
            {
                ConcessionName = ConcessionNameEntry.Text,
                StoreName = ConcessionNameEntry.Text,
                Username = ConcessionNameEntry.Text.Replace(" ", "").ToLower(),
                Password = TempPasswordEntry.Text,
                TemporaryPassword = TempPasswordEntry.Text,
                DateCreated = DateCreatedPicker.Date,
                IsActive = ActiveSwitch.IsToggled,
                IsFirstLogin = true
            };

            await _database.SaveConcessionaireAsync(concessionaire);

            await DisplayAlert("Success", "Successfully Registered", "OK");
            await Navigation.PopAsync();
        }
    }
}
