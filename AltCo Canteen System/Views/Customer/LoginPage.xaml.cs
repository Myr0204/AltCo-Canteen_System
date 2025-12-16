using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class LoginPage : ContentPage
    {
        private DatabaseService _database;
        private bool _isPasswordVisible = false;

        public LoginPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
        }

        private void OnTogglePasswordVisibility(object sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;
            PasswordEntry.IsPassword = !_isPasswordVisible;
        }

        private async void OnForgotPasswordClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CustomerForgotPasswordPage());
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SignUpPage());
        }

        private async void OnLoginButtonClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter username and password", "OK");
                return;
            }

            var user = await _database.LoginAsync(UsernameEntry.Text, PasswordEntry.Text);

            if (user != null)
            {
                // Store logged in user
                Preferences.Set("UserId", user.Id);
                Preferences.Set("UserName", user.FullName);
                Preferences.Set("UserRole", user.Role.ToString());

                await Navigation.PushAsync(new CustomerHomePage());
            }
            else
            {
                await DisplayAlert("Error", "Invalid username or password", "OK");
            }
        }
    }
}