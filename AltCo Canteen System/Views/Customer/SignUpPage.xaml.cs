using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Text.RegularExpressions;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class SignUpPage : ContentPage
    {
        private DatabaseService _database;

        public SignUpPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(FullNameEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
                string.IsNullOrWhiteSpace(EmailEntry.Text) ||
                string.IsNullOrWhiteSpace(UsernameEntry.Text))
            {
                await DisplayAlert("Error", "Please fill all fields", "OK");
                return;
            }

            // Email validation
            if (!IsValidEmail(EmailEntry.Text))
            {
                await DisplayAlert("Error", "Please enter a valid email address", "OK");
                return;
            }

            // Check if username exists
            var existingUser = await _database.GetUserByUsernameAsync(UsernameEntry.Text);
            if (existingUser != null)
            {
                await DisplayAlert("Error", "Username already exists", "OK");
                return;
            }

            // Generate School ID (you can modify this logic)
            string schoolId = "20" + DateTime.Now.Year.ToString().Substring(2) +
                             new Random().Next(10000, 99999).ToString();

            var user = new User
            {
                FullName = FullNameEntry.Text,
                Email = EmailEntry.Text,
                Username = UsernameEntry.Text,
                Password = PasswordEntry.Text, // Should be hashed in production
                SchoolId = schoolId,
                DateOfBirth = DateOfBirthPicker.Date,
                Role = UserRole.Customer,
                CreatedAt = DateTime.Now
            };

            await _database.SaveUserAsync(user);

            await DisplayAlert("Success", "Successfully Registered", "OK");
            await Navigation.PopToRootAsync();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}
