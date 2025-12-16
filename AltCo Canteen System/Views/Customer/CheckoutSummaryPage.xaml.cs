using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Customer
{
    public class CheckoutItemViewModel
    {
        public int MenuItemId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }
        public int ConcessionaireId { get; set; }
        public string OrderDate { get; set; }
    }

    public partial class CheckoutSummaryPage : ContentPage
    {
        private ObservableCollection<CheckoutItemViewModel> _orderItems;
        private decimal _totalAmount;
        private List<CartItem> _originalItems;

        public CheckoutSummaryPage(List<CartItem> items)
        {
            InitializeComponent();
            _originalItems = items;
            
            // Convert to view models with current date
            var currentDateTime = DateTime.Now.ToString("d MMMM, hh:mm tt");
            _orderItems = new ObservableCollection<CheckoutItemViewModel>(
                items.Select(item => new CheckoutItemViewModel
                {
                    MenuItemId = item.MenuItemId,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = item.Quantity,
                    ImagePath = item.ImagePath,
                    ConcessionaireId = item.ConcessionaireId,
                    OrderDate = currentDateTime
                }).ToList()
            );
            
            OrderItemsCollectionView.ItemsSource = _orderItems;
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            _totalAmount = _orderItems.Sum(item => item.Price * item.Quantity);
            TotalLabel.Text = $"PHP{_totalAmount:F0}";
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnClaimClicked(object sender, EventArgs e)
        {
            // Generate order number
            var orderNumber = $"#{DateTime.Now:yyyyMMddHHmmss}";

            // Navigate to payment page with original cart items
            await Navigation.PushAsync(new PaymentPage(_originalItems, orderNumber));
        }
    }
}