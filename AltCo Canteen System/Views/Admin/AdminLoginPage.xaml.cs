using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Views.Admin
{
    public partial class AdminLoginPage : ContentPage
    {
        private DatabaseService _database;
        private bool _isPasswordVisible = false;

        public AdminLoginPage()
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
            await DisplayAlert("Forgot Password", "Please contact system administrator to reset your password.", "OK");
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter username and password", "OK");
                return;
            }

            var user = await _database.LoginAsync(UsernameEntry.Text, PasswordEntry.Text);

            if (user != null && user.Role == UserRole.Admin)
            {
                Preferences.Set("UserId", user.Id);
                Preferences.Set("UserName", user.FullName);
                Preferences.Set("UserRole", "Admin");

                await Navigation.PushAsync(new AdminHomePage());
            }
            else
            {
                await DisplayAlert("Error", "Invalid admin credentials", "OK");
            }
        }
    }
}