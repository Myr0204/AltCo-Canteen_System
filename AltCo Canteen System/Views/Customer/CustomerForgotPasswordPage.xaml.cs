using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CustomerForgotPasswordPage : ContentPage
    {
        private DatabaseService _database;
        private bool _isOldPasswordVisible = false;
        private bool _isNewPasswordVisible = false;
        private bool _isConfirmPasswordVisible = false;

        public CustomerForgotPasswordPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void OnToggleOldPasswordVisibility(object sender, EventArgs e)
        {
            _isOldPasswordVisible = !_isOldPasswordVisible;
            OldPasswordEntry.IsPassword = !_isOldPasswordVisible;
        }

        private void OnToggleNewPasswordVisibility(object sender, EventArgs e)
        {
            _isNewPasswordVisible = !_isNewPasswordVisible;
            NewPasswordEntry.IsPassword = !_isNewPasswordVisible;
        }

        private void OnToggleConfirmPasswordVisibility(object sender, EventArgs e)
        {
            _isConfirmPasswordVisible = !_isConfirmPasswordVisible;
            ConfirmPasswordEntry.IsPassword = !_isConfirmPasswordVisible;
        }

        private async void OnResetPasswordClicked(object sender, EventArgs e)
        {
            // Validation: Check if all fields are filled
            if (string.IsNullOrWhiteSpace(EmailOrUsernameEntry.Text))
            {
                await DisplayAlert("Error", "Please enter your email or username", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(OldPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter your old password", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(NewPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please enter a new password", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Please confirm your new password", "OK");
                return;
            }

            // Validation: Check password length
            if (NewPasswordEntry.Text.Length < 6)
            {
                await DisplayAlert("Error", "New password must be at least 6 characters long", "OK");
                return;
            }

            // Validation: Check if new password and confirm password match
            if (NewPasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                await DisplayAlert("Error", "New password and confirm password do not match", "OK");
                return;
            }

            // Validation: Check if new password is different from old password
            if (OldPasswordEntry.Text == NewPasswordEntry.Text)
            {
                await DisplayAlert("Error", "New password must be different from old password", "OK");
                return;
            }

            try
            {
                // Find user by username or email
                var user = await _database.GetUserByUsernameAsync(EmailOrUsernameEntry.Text);
                if (user == null)
                {
                    user = await _database.GetUserByEmailAsync(EmailOrUsernameEntry.Text);
                }

                // Validation: Check if user exists
                if (user == null)
                {
                    await DisplayAlert("Error", "Email or username not found", "OK");
                    return;
                }

                // Validation: Verify old password matches
                if (user.Password != OldPasswordEntry.Text)
                {
                    await DisplayAlert("Error", "Old password is incorrect", "OK");
                    return;
                }

                // All validations passed - Update password
                user.Password = NewPasswordEntry.Text;
                await _database.SaveUserAsync(user);

                await DisplayAlert("Success", "Password reset successfully! You can now login with your new password.", "OK");

                // Navigate back to login
                await Navigation.PopToRootAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to reset password: {ex.Message}", "OK");
            }
        }

        private async void OnBackToLoginClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}