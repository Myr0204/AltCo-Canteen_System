namespace AltCo_Canteen_System.Views.Admin
{
    public partial class AdminHomePage : ContentPage
    {
        public AdminHomePage()
        {
            InitializeComponent();
        }

        private async void OnViewConcessionsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConcessionListPage());
        }

        private async void OnCreateClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddConcessionPage());
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            // Clear preferences and navigate back to role selection page
            Preferences.Remove("UserId");
            Preferences.Remove("UserName");
            Preferences.Remove("UserRole");
            
            // Pop back to the role selection page (remove AdminHomePage and AdminLoginPage from stack)
            var navigationStack = Navigation.NavigationStack.ToList();
            if (navigationStack.Count > 1)
            {
                // Pop to the first page (RoleSelectionPage)
                await Navigation.PopToRootAsync();
            }
        }
    }
}