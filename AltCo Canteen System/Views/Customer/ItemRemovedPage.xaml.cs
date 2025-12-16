namespace AltCo_Canteen_System.Views.Customer
{
    public partial class ItemRemovedPage : ContentPage
    {
        public ItemRemovedPage()
        {
            InitializeComponent();
            
            // Auto-navigate back after 2 seconds
            StartAutoNavigateTimer();
        }

        private async void StartAutoNavigateTimer()
        {
            await Task.Delay(2000);
            await Navigation.PopAsync();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnBackToCartClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}