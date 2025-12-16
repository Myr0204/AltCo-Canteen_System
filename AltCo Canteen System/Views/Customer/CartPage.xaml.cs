using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CartPage : ContentPage
    {
        private ObservableCollection<CartItem> _cartItems;
        private DatabaseService _database;

        public CartPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _cartItems = new ObservableCollection<CartItem>();
            CartItemsCollectionView.ItemsSource = _cartItems;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadCartItems();
        }

        private void LoadCartItems()
        {
            _cartItems.Clear();
            
            // Load actual cart items from CartService
            var cartItems = CartService.Instance.GetCartItems();
            
            foreach (var item in cartItems)
            {
                _cartItems.Add(item);
            }

            UpdateCartCount();
        }

        private void UpdateCartCount()
        {
            int totalCount = CartService.Instance.GetCartCount();
            Preferences.Set("CartItemCount", totalCount);
        }

        private void OnSelectAllChanged(object sender, CheckedChangedEventArgs e)
        {
            foreach (var item in _cartItems)
            {
                item.IsSelected = e.Value;
            }
        }

        private void OnItemCheckChanged(object sender, CheckedChangedEventArgs e)
        {
            // Check if all items are selected to update "Select All" checkbox
            SelectAllCheckBox.CheckedChanged -= OnSelectAllChanged;
            SelectAllCheckBox.IsChecked = _cartItems.All(item => item.IsSelected);
            SelectAllCheckBox.CheckedChanged += OnSelectAllChanged;
        }

        private async void OnCheckoutSingleClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as CartItem;

            if (item != null)
            {
                var itemsToCheckout = new List<CartItem> { item };
                await Navigation.PushAsync(new CheckoutSummaryPage(itemsToCheckout));
            }
        }

        private async void OnCheckoutSelectedClicked(object sender, EventArgs e)
        {
            var selectedItems = _cartItems.Where(item => item.IsSelected).ToList();

            if (!selectedItems.Any())
            {
                await DisplayAlert("No Selection", "Please select items to checkout", "OK");
                return;
            }

            await Navigation.PushAsync(new CheckoutSummaryPage(selectedItems));
        }

        private async void OnRemoveSelectedClicked(object sender, EventArgs e)
        {
            var selectedItems = _cartItems.Where(item => item.IsSelected).ToList();

            if (!selectedItems.Any())
            {
                await DisplayAlert("No Selection", "Please select items to remove", "OK");
                return;
            }

            // Remove from CartService
            CartService.Instance.RemoveMultiple(selectedItems);

            // Remove from UI
            foreach (var item in selectedItems)
            {
                _cartItems.Remove(item);
            }

            UpdateCartCount();

            // Navigate to ItemRemovedPage
            await Navigation.PushAsync(new ItemRemovedPage());
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}