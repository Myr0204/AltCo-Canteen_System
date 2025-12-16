using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Admin
{
    public partial class UpdateConcessionPage : ContentPage
    {
        private DatabaseService _database;

        public UpdateConcessionPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ConcessionSearchEntry.Text))
            {
                await DisplayAlert("Error", "Please enter concession name", "OK");
                return;
            }

            var concessionaire = await _database.GetConcessionaireByNameAsync(ConcessionSearchEntry.Text);

            if (concessionaire == null)
            {
                await DisplayAlert("Error", "The concession name entered does not exist", "OK");
                return;
            }

            if (!string.IsNullOrWhiteSpace(UpdateNameEntry.Text))
            {
                concessionaire.ConcessionName = UpdateNameEntry.Text;
                concessionaire.StoreName = UpdateNameEntry.Text;
            }

            concessionaire.IsActive = ActiveSwitch.IsToggled;

            await _database.SaveConcessionaireAsync(concessionaire);

            await DisplayAlert("Success", "Concessionaire Updated Successfully", "OK");
            await Navigation.PopAsync();
        }
    }
}