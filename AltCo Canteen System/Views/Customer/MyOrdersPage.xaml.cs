using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Customer
{
    // Group class for date-based grouping
    public class OrderDateGroup : ObservableCollection<CustomerOrderViewModel>
    {
        public string DateLabel { get; set; }
        public DateTime Date { get; set; }

        public OrderDateGroup(string dateLabel, DateTime date, IEnumerable<CustomerOrderViewModel> orders) : base(orders)
        {
            DateLabel = dateLabel;
            Date = date;
        }
    }

    public class CustomerOrderViewModel : BindableObject
    {
        private OrderStatus _status;

        public int OrderId { get; set; }
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public string StoreName { get; set; }
        public string ImagePath { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int Quantity { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        
        public bool HasStoreName => !string.IsNullOrEmpty(StoreName);
        
        public OrderStatus Status
        {
            get => _status;
            set
            {
                _status = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsActive));
                OnPropertyChanged(nameof(IsCompleted));
                OnPropertyChanged(nameof(IsCancelled));
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusColor));
            }
        }

        public bool IsActive => Status == OrderStatus.Active || Status == OrderStatus.Prepping || Status == OrderStatus.Serving;
        public bool IsCompleted => Status == OrderStatus.Completed;
        public bool IsCancelled => Status == OrderStatus.Cancelled;

        public string StatusText
        {
            get
            {
                return Status switch
                {
                    OrderStatus.Active => "Order Received",
                    OrderStatus.Prepping => "Preparing Your Order",
                    OrderStatus.Serving => "Ready for Pickup!",
                    OrderStatus.Completed => "Completed",
                    OrderStatus.Cancelled => "Cancelled",
                    _ => "Unknown"
                };
            }
        }

        public Color StatusColor
        {
            get
            {
                return Status switch
                {
                    OrderStatus.Active => Color.FromArgb("#2196F3"),      // Blue
                    OrderStatus.Prepping => Color.FromArgb("#FF9800"),    // Orange
                    OrderStatus.Serving => Color.FromArgb("#4CAF50"),     // Green
                    OrderStatus.Completed => Color.FromArgb("#006837"),   // Dark Green
                    OrderStatus.Cancelled => Color.FromArgb("#DC3545"),   // Red
                    _ => Color.FromArgb("#999999")                        // Gray
                };
            }
        }
    }

    public partial class MyOrdersPage : ContentPage
    {
        private DatabaseService _database;
        private ObservableCollection<CustomerOrderViewModel> _allOrders;
        private ObservableCollection<OrderDateGroup> _groupedOrders;
        private string _currentTab = "Active";

        public MyOrdersPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _allOrders = new ObservableCollection<CustomerOrderViewModel>();
            _groupedOrders = new ObservableCollection<OrderDateGroup>();
            OrdersCollectionView.ItemsSource = _groupedOrders;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadOrders();
            
            // Check for new notifications and show if any
            await CheckForNewNotifications();
        }

        private async Task LoadOrders()
        {
            try
            {
                var customerId = Preferences.Get("UserId", 0);
                var orders = await _database.GetOrdersByCustomerAsync(customerId);

                _allOrders.Clear();

                foreach (var order in orders)
                {
                    // Get store info
                    var concessionaire = await _database.GetConcessionaireByIdAsync(order.ConcessionaireId);
                    var storeName = concessionaire?.StoreName ?? "Store";

                    // Get order items for this order
                    var orderItems = await _database.GetOrderItemsByOrderIdAsync(order.Id);
                    
                    foreach (var item in orderItems)
                    {
                        _allOrders.Add(new CustomerOrderViewModel
                        {
                            OrderId = order.Id,
                            MenuItemId = item.MenuItemId,
                            MenuItemName = item.MenuItemName,
                            StoreName = storeName,
                            ImagePath = string.IsNullOrEmpty(item.ImagePath) ? "placeholder.png" : item.ImagePath,
                            OrderDate = order.OrderDate,
                            TotalAmount = item.Price * item.Quantity,
                            Quantity = item.Quantity,
                            PaymentMethod = order.PaymentMethod,
                            Status = order.Status
                        });
                    }
                }

                FilterOrders();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load orders: {ex.Message}", "OK");
            }
        }

        private void FilterOrders()
        {
            _groupedOrders.Clear();

            IEnumerable<CustomerOrderViewModel> filteredOrders = _currentTab switch
            {
                "Active" => _allOrders.Where(o => o.IsActive),
                "Completed" => _allOrders.Where(o => o.IsCompleted),
                "Cancelled" => _allOrders.Where(o => o.IsCancelled),
                _ => _allOrders
            };

            var orderedList = filteredOrders.OrderByDescending(o => o.OrderDate).ToList();

            // Group orders by date
            var grouped = orderedList
                .GroupBy(o => o.OrderDate.Date)
                .OrderByDescending(g => g.Key)
                .Select(g => 
                {
                    string dateLabel = GetDateLabel(g.Key);
                    return new OrderDateGroup(dateLabel, g.Key, g);
                })
                .ToList();

            foreach (var group in grouped)
            {
                _groupedOrders.Add(group);
            }

            // Update empty state
            bool hasOrders = _groupedOrders.Any();
            EmptyStateView.IsVisible = !hasOrders;
            EmptyStateMessage.Text = _currentTab switch
            {
                "Active" => "No active orders at the moment",
                "Completed" => "No completed orders yet",
                "Cancelled" => "No cancelled orders",
                _ => "Start ordering delicious food!"
            };
        }

        private string GetDateLabel(DateTime date)
        {
            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);

            if (date.Date == today)
                return "Today";
            else if (date.Date == yesterday)
                return "Yesterday";
            else if (date.Year == today.Year)
                return date.ToString("MMMM dd");
            else
                return date.ToString("MMMM dd, yyyy");
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            await LoadOrders();
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }

        private void OnActiveTabClicked(object sender, EventArgs e)
        {
            _currentTab = "Active";
            UpdateTabButtons();
            FilterOrders();
        }

        private void OnCompletedTabClicked(object sender, EventArgs e)
        {
            _currentTab = "Completed";
            UpdateTabButtons();
            FilterOrders();
        }

        private void OnCancelledTabClicked(object sender, EventArgs e)
        {
            _currentTab = "Cancelled";
            UpdateTabButtons();
            FilterOrders();
        }

        private void UpdateTabButtons()
        {
            // Reset all buttons
            ActiveTabButton.BackgroundColor = Colors.Transparent;
            ActiveTabButton.TextColor = Color.FromArgb("#666666");
            CompletedTabButton.BackgroundColor = Colors.Transparent;
            CompletedTabButton.TextColor = Color.FromArgb("#666666");
            CancelledTabButton.BackgroundColor = Colors.Transparent;
            CancelledTabButton.TextColor = Color.FromArgb("#666666");

            // Highlight active tab
            switch (_currentTab)
            {
                case "Active":
                    ActiveTabButton.BackgroundColor = Color.FromArgb("#006837");
                    ActiveTabButton.TextColor = Colors.White;
                    break;
                case "Completed":
                    CompletedTabButton.BackgroundColor = Color.FromArgb("#006837");
                    CompletedTabButton.TextColor = Colors.White;
                    break;
                case "Cancelled":
                    CancelledTabButton.BackgroundColor = Color.FromArgb("#006837");
                    CancelledTabButton.TextColor = Colors.White;
                    break;
            }
        }

        private async void OnViewReceiptClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var orderVM = button?.CommandParameter as CustomerOrderViewModel;

            if (orderVM == null) return;

            // Generate receipt
            string receipt = $"===== DIGITAL RECEIPT =====\n\n" +
                           $"Order #: {orderVM.OrderId}\n" +
                           $"Date: {orderVM.OrderDate:MMM dd, yyyy hh:mm tt}\n" +
                           $"Store: {orderVM.StoreName}\n" +
                           $"===========================\n\n" +
                           $"ITEM DETAILS\n" +
                           $"{orderVM.MenuItemName}\n" +
                           $"Quantity: {orderVM.Quantity}\n" +
                           $"Price: PHP {orderVM.TotalAmount:F2}\n" +
                           $"===========================\n\n" +
                           $"Payment Method: {orderVM.PaymentMethod}\n" +
                           $"Status: {orderVM.StatusText}\n" +
                           $"===========================\n\n" +
                           $"Thank you for your order!\n" +
                           $"AltCo Canteen System";

            await DisplayAlert("Receipt", receipt, "OK");
        }

        private async void OnOrderAgainClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var orderVM = button?.CommandParameter as CustomerOrderViewModel;

            if (orderVM == null) return;

            bool confirm = await DisplayAlert("Order Again?",
                $"Would you like to order {orderVM.MenuItemName} again?",
                "Yes", "No");

            if (!confirm) return;

            // Add item to cart and navigate to cart
            try
            {
                var menuItem = await _database.GetMenuItemByIdAsync(orderVM.MenuItemId);
                
                if (menuItem == null || !menuItem.IsAvailable)
                {
                    await DisplayAlert("Sorry", "This item is currently unavailable", "OK");
                    return;
                }

                var cartItem = new CartItem
                {
                    MenuItemId = menuItem.Id,
                    ConcessionaireId = menuItem.ConcessionaireId,
                    Name = menuItem.Name,
                    Price = menuItem.Price,
                    ImagePath = menuItem.ImagePath,
                    Quantity = 1
                };

                CartService.Instance.AddToCart(cartItem);
                await DisplayAlert("Added", "Item added to cart!", "OK");
                
                // Navigate to cart page
                await Navigation.PushAsync(new CartPage());
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to add item: {ex.Message}", "OK");
            }
        }

        private async void OnTrackOrderClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var orderVM = button?.CommandParameter as CustomerOrderViewModel;

            if (orderVM == null) return;

            string statusDetails = $"Order Status: {orderVM.StatusText}\n\n";
            
            statusDetails += orderVM.Status switch
            {
                OrderStatus.Active => "Your order has been received and is waiting to be prepared.",
                OrderStatus.Prepping => "The concessionaire is preparing your order right now!",
                OrderStatus.Serving => "Your order is ready for pickup! Please proceed to the counter.",
                _ => "Order status information"
            };

            statusDetails += $"\n\nOrder ID: #{orderVM.OrderId}\n";
            statusDetails += $"Ordered: {orderVM.OrderDate:MMM dd, hh:mm tt}";

            await DisplayAlert("Order Tracking", statusDetails, "OK");
        }

        private async Task CheckForNewNotifications()
        {
            try
            {
                int customerId = Preferences.Get("UserId", 0);
                var unreadNotifications = await NotificationService.Instance.GetUnreadNotificationsAsync(customerId);
                
                if (unreadNotifications.Count > 0)
                {
                    var latestNotif = unreadNotifications.First();
                    
                    bool viewNotif = await DisplayAlert(
                        $"?? {latestNotif.Title}",
                        latestNotif.Message + $"\n\n({unreadNotifications.Count} unread notifications)",
                        "View All",
                        "Dismiss"
                    );
                    
                    if (viewNotif)
                    {
                        await Navigation.PushAsync(new NotificationPage());
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Check notifications error: {ex.Message}");
            }
        }
    }
}