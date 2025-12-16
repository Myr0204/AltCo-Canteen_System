using AltCo_Canteen_System.Views;

namespace AltCo_Canteen_System
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // TEMPORARY: Clear preferences to fix navigation issue
            // Remove this line after first successful run
            Preferences.Clear();

            // Start with SplashPage
            MainPage = new NavigationPage(new SplashPage())
            {
                BarBackgroundColor = Color.FromArgb("#006837"),
                BarTextColor = Colors.White,
                BackgroundColor = Color.FromArgb("#006837") // Match splash background
            };
        }
    }
}