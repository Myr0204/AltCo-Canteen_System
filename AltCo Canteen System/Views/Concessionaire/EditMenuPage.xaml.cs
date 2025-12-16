using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class EditMenuPage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        public ObservableCollection<MenuItemModel> MenuItems { get; set; }

        public EditMenuPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = Preferences.Get("ConcessionaireId", 0);
            MenuItems = new ObservableCollection<MenuItemModel>();
            
            // Add converters
            Resources.Add("BoolToColorConverter", new BoolToColorConverter());
            Resources.Add("BoolToStatusConverter", new BoolToStatusConverter());
            
            LoadMenuItems();
        }

        private async void LoadMenuItems()
        {
            var items = await _database.GetMenuItemsByConcessionaireAsync(_concessionaireId);
            MenuItems.Clear();
            foreach (var item in items)
            {
                MenuItems.Add(item);
            }
            MenuItemsCollectionView.ItemsSource = MenuItems;
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnAddMenuClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddMenuItemPage());
        }

        private async void OnEditItemClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var menuItem = button?.CommandParameter as MenuItemModel;

            if (menuItem != null)
            {
                await Navigation.PushAsync(new AddMenuItemPage(menuItem));
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadMenuItems();
        }
    }
    
    // Converter for availability status color
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
            {
                return isAvailable ? Color.FromArgb("#006837") : Color.FromArgb("#DC3545");
            }
            return Color.FromArgb("#999999");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    
    // Converter for availability status text
    public class BoolToStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
            {
                return isAvailable ? "Available" : "Not Available";
            }
            return "Unknown";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}