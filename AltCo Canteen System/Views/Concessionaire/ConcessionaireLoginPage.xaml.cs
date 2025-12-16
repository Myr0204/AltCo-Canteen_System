using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class ConcessionaireLoginPage : ContentPage
    {
        private DatabaseService _database;
        private bool _isPasswordVisible = false;

        public ConcessionaireLoginPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void OnTogglePasswordVisibility(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            PasswordEntry.IsPassword = !_isPasswordVisible;
        }

        private async void OnForgotPasswordClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConcessionaireForgotPasswordPage());
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter username and password", "OK");
                return;
            }

            var concessionaire = await _database.LoginConcessionaireAsync(UsernameEntry.Text, PasswordEntry.Text);

            if (concessionaire != null)
            {
                if (!concessionaire.IsActive)
                {
                    await DisplayAlert("Error", "Your account is inactive. Please contact admin.", "OK");
                    return;
                }

                Preferences.Set("ConcessionaireId", concessionaire.Id);
                Preferences.Set("ConcessionaireName", concessionaire.ConcessionName);
                Preferences.Set("UserRole", "Concessionaire");

                await Navigation.PushAsync(new ConcessionaireHomePage());
            }
            else
            {
                await DisplayAlert("Error", "Invalid username or password", "OK");
            }
        }
    }
}