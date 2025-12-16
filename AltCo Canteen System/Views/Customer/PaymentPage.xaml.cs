using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class PaymentPage : ContentPage
    {
        private List<CartItem> _orderItems;
        private string _orderNumber;
        private DatabaseService _database;

        public PaymentPage(List<CartItem> orderItems, string orderNumber)
        {
            InitializeComponent();
            _orderItems = orderItems;
            _orderNumber = orderNumber;
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnPaymentMethodSelected(object sender, EventArgs e)
        {
            var button = sender as Button;
            string paymentMethod = button?.CommandParameter?.ToString();

            if (string.IsNullOrEmpty(paymentMethod))
                return;

            bool confirm = await DisplayAlert("Confirm Payment",
                $"Proceed with {paymentMethod} payment?", "Yes", "No");

            if (!confirm)
                return;

            try
            {
                var customerId = Preferences.Get("UserId", 0);
                var concessionaireId = _orderItems.First().ConcessionaireId;

                // Create the order
                var order = new Order
                {
                    CustomerId = customerId,
                    ConcessionaireId = concessionaireId,
                    TotalAmount = _orderItems.Sum(item => item.Price * item.Quantity),
                    Status = OrderStatus.Active,
                    PaymentMethod = paymentMethod switch
                    {
                        "Cash" => PaymentMethod.Cash,
                        "GCash" => PaymentMethod.GCash,
                        "Maya" => PaymentMethod.Maya,
                        _ => PaymentMethod.Cash
                    },
                    OrderDate = DateTime.Now
                };

                // Save the order first to get the order ID
                await _database.SaveOrderAsync(order);

                // Get the saved order to retrieve its ID
                var savedOrders = await _database.GetOrdersByCustomerAsync(customerId);
                var savedOrder = savedOrders.OrderByDescending(o => o.OrderDate).FirstOrDefault();

                if (savedOrder != null)
                {
                    // Save each order item and deduct stock
                    foreach (var cartItem in _orderItems)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = savedOrder.Id,
                            MenuItemId = cartItem.MenuItemId,
                            MenuItemName = cartItem.Name,
                            Price = cartItem.Price,
                            Quantity = cartItem.Quantity,
                            ImagePath = cartItem.ImagePath
                        };

                        await _database.SaveOrderItemAsync(orderItem);

                        // Deduct stock from menu item
                        bool stockUpdated = await _database.UpdateMenuItemStockAsync(cartItem.MenuItemId, cartItem.Quantity);
                        
                        if (!stockUpdated)
                        {
                            await DisplayAlert("Warning", 
                                $"Stock for {cartItem.Name} might be insufficient. Please check with the store.", 
                                "OK");
                        }
                    }

                    // Remove ordered items from cart
                    CartService.Instance.RemoveMultiple(_orderItems);

                    // Clear cart count
                    Preferences.Set("CartItemCount", CartService.Instance.GetCartCount());

                    await DisplayAlert("Success", "Order placed successfully!", "OK");
                    
                    // Navigate back to Customer Homepage instead of root
                    await NavigateToCustomerHomePage();
                }
                else
                {
                    await DisplayAlert("Error", "Failed to create order. Please try again.", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to place order: {ex.Message}", "OK");
            }
        }

        private async Task NavigateToCustomerHomePage()
        {
            // Get the navigation stack
            var navigationStack = Navigation.NavigationStack.ToList();
            
            // Find the CustomerHomePage in the stack
            var customerHomePage = navigationStack.FirstOrDefault(p => p is CustomerHomePage);
            
            if (customerHomePage != null)
            {
                // Remove all pages after CustomerHomePage
                var pagesToRemove = new List<Page>();
                bool foundHomePage = false;
                
                foreach (var page in navigationStack)
                {
                    if (page == customerHomePage)
                    {
                        foundHomePage = true;
                        continue;
                    }
                    
                    if (foundHomePage)
                    {
                        pagesToRemove.Add(page);
                    }
                }
                
                // Remove all pages after home page
                foreach (var page in pagesToRemove)
                {
                    Navigation.RemovePage(page);
                }
                
                // Pop to the home page
                await Navigation.PopAsync();
            }
            else
            {
                // If CustomerHomePage is not in the stack, reset navigation to home
                Application.Current.MainPage = new NavigationPage(new CustomerHomePage());
            }
        }
    }
}