using AltCo_Canteen_System.Views.Admin;
using AltCo_Canteen_System.Views.Admin;
using AltCo_Canteen_System.Views.Concessionaire;
using AltCo_Canteen_System.Views.Customer;

namespace AltCo_Canteen_System.Views
{
    public partial class RoleSelectionPage : ContentPage
    {
        public RoleSelectionPage()
        {
            InitializeComponent();
        }

        private async void OnAdminClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminLoginPage());
        }

        private async void OnConcessionClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConcessionaireLoginPage());
        }

        private async void OnCustomerClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CustomerLoginPage());
        }
    }
}