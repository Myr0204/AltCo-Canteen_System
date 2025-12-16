using AltCo_Canteen_System.Views.Admin;
using AltCo_Canteen_System.Views.Customer;
using AltCo_Canteen_System.Views.Concessionaire;

namespace AltCo_Canteen_System.Views
{
    public partial class SplashPage : ContentPage
    {
        public SplashPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await NavigateToMainPage();
        }

        private async Task NavigateToMainPage()
        {
            // Show splash for 3 seconds
            await Task.Delay(3000);

            try
            {
                // Check if user is already logged in
                var userId = Preferences.Get("UserId", 0);
                var concessionaireId = Preferences.Get("ConcessionaireId", 0);
                var userRole = Preferences.Get("UserRole", string.Empty);

                ContentPage targetPage;

                // Navigate based on stored credentials
                if (!string.IsNullOrEmpty(userRole))
                {
                    switch (userRole)
                    {
                        case "Admin":
                            targetPage = new AdminHomePage();
                            break;
                        case "Concessionaire":
                            if (concessionaireId != 0)
                            {
                                targetPage = new ConcessionaireHomePage();
                            }
                            else
                            {
                                targetPage = new RoleSelectionPage();
                            }
                            break;
                        case "Customer":
                            if (userId != 0)
                            {
                                targetPage = new CustomerHomePage();
                            }
                            else
                            {
                                targetPage = new RoleSelectionPage();
                            }
                            break;
                        default:
                            targetPage = new RoleSelectionPage();
                            break;
                    }
                }
                else
                {
                    // No user logged in, go to RoleSelectionPage
                    targetPage = new RoleSelectionPage();
                }

                await Navigation.PushAsync(targetPage);

                // Remove splash page from navigation stack
                Navigation.RemovePage(this);
            }
            catch (Exception ex)
            {
                // If navigation fails, clear preferences and go to RoleSelectionPage
                System.Diagnostics.Debug.WriteLine($"Navigation error: {ex.Message}");
                Preferences.Clear();
                await Navigation.PushAsync(new RoleSelectionPage());
                Navigation.RemovePage(this);
            }
        }
    }
}
