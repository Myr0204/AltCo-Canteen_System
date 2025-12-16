using AltCo_Canteen_System.Views.Customer;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CustomerProfileSidebar : ContentView
    {
        public event EventHandler MyOrdersClicked;
        public event EventHandler LogoutClicked;
        public event EventHandler HomeClicked;

        public CustomerProfileSidebar()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            var userName = Preferences.Get("UserName", "Guest User");
            var userId = Preferences.Get("UserId", 0);
            var schoolId = Preferences.Get("SchoolId", "");

            UserNameLabel.Text = userName;

            if (!string.IsNullOrEmpty(schoolId))
            {
                StudentIdLabel.Text = $"Student ID: {schoolId}";
            }
            else
            {
                // Generate a placeholder ID if not stored
                StudentIdLabel.Text = $"Student ID: 2020{userId:D5}";
            }
        }

        private void OnHomeClicked(object sender, EventArgs e)
        {
            HomeClicked?.Invoke(this, EventArgs.Empty);
        }

        private void OnMyOrdersClicked(object sender, EventArgs e)
        {
            MyOrdersClicked?.Invoke(this, EventArgs.Empty);
        }

        private void OnLogoutClicked(object sender, EventArgs e)
        {
            LogoutClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}