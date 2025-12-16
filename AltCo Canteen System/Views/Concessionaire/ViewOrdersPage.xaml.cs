using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    // Group class for date-based grouping
    public class ConcessionaireOrderDateGroup : ObservableCollection<ConcessionaireOrderViewModel>
    {
        public string DateLabel { get; set; }
        public DateTime Date { get; set; }

        public ConcessionaireOrderDateGroup(string dateLabel, DateTime date, IEnumerable<ConcessionaireOrderViewModel> orders) : base(orders)
        {
            DateLabel = dateLabel;
            Date = date;
        }
    }

    public class ConcessionaireOrderViewModel : BindableObject
    {
        private OrderStatus _status;

        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string MenuItemName { get; set; }
        public string ImagePath { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        
        public bool HasCustomerName => !string.IsNullOrEmpty(CustomerName);
        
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
                    OrderStatus.Active => "New Order",
                    OrderStatus.Prepping => "Preparing",
                    OrderStatus.Serving => "Ready for Pickup",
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

    public partial class ViewOrdersPage : ContentPage
    {
        private DatabaseService _database;
        private ObservableCollection<ConcessionaireOrderViewModel> _allOrders;
        private ObservableCollection<ConcessionaireOrderDateGroup> _groupedOrders;
        private string _currentTab = "Active";

        public ViewOrdersPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _allOrders = new ObservableCollection<ConcessionaireOrderViewModel>();
            _groupedOrders = new ObservableCollection<ConcessionaireOrderDateGroup>();
            OrdersCollectionView.ItemsSource = _groupedOrders;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadOrders();
        }

        private async Task LoadOrders()
        {
            try
            {
                var concessionaireId = Preferences.Get("ConcessionaireId", 0);
                var orders = await _database.GetOrdersByConcessionaireAsync(concessionaireId);

                _allOrders.Clear();

                foreach (var order in orders)
                {
                    // Get customer info
                    var customer = await _database.GetUserByIdAsync(order.CustomerId);
                    var customerName = customer?.FullName ?? "Customer";

                    // Get order items for this order
                    var orderItems = await _database.GetOrderItemsByOrderIdAsync(order.Id);
                    
                    foreach (var item in orderItems)
                    {
                        _allOrders.Add(new ConcessionaireOrderViewModel
                        {
                            OrderId = order.Id,
                            CustomerId = order.CustomerId,
                            CustomerName = customerName,
                            MenuItemName = item.MenuItemName,
                            ImagePath = string.IsNullOrEmpty(item.ImagePath) ? "placeholder.png" : item.ImagePath,
                            OrderDate = order.OrderDate,
                            Price = item.Price * item.Quantity,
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

            IEnumerable<ConcessionaireOrderViewModel> filteredOrders = _currentTab switch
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
                    return new ConcessionaireOrderDateGroup(dateLabel, g.Key, g);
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
                _ => "No orders yet"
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
            await DisplayAlert("Refreshed", "Orders have been updated", "OK");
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

        private async void OnUpdateStatusClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var orderVM = button?.CommandParameter as ConcessionaireOrderViewModel;

            if (orderVM == null) return;

            string currentStatusText = orderVM.StatusText;
            string action = await DisplayActionSheet(
                $"Update Order Status (Current: {currentStatusText})",
                "Cancel",
                null,
                "Start Preparing",
                "Ready for Pickup",
                "Mark as Completed"
            );

            try
            {
                OrderStatus newStatus = orderVM.Status;

                if (action == "Start Preparing")
                    newStatus = OrderStatus.Prepping;
                else if (action == "Ready for Pickup")
                    newStatus = OrderStatus.Serving;
                else if (action == "Mark as Completed")
                    newStatus = OrderStatus.Completed;
                else
                    return;

                // Update order status in database
                await _database.UpdateOrderStatusAsync(orderVM.OrderId, newStatus);
                
                // Send notification to customer
                var order = await _database.GetOrderByIdAsync(orderVM.OrderId);
                if (order != null)
                {
                    var concessionaire = await _database.GetConcessionaireByIdAsync(order.ConcessionaireId);
                    string storeName = concessionaire?.StoreName ?? "Store";
                    
                    await NotificationService.Instance.SendOrderStatusNotificationAsync(
                        order.CustomerId, 
                        orderVM.OrderId, 
                        newStatus,
                        storeName
                    );
                }
                
                await DisplayAlert("Success", $"Order status updated to: {action}\n\nCustomer has been notified.", "OK");
                await LoadOrders();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to update order: {ex.Message}", "OK");
            }
        }

        private async void OnCancelOrderClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var orderVM = button?.CommandParameter as ConcessionaireOrderViewModel;

            if (orderVM == null) return;

            bool confirm = await DisplayAlert("Cancel Order",
                $"Are you sure you want to cancel this order?\n\n{orderVM.MenuItemName} x{orderVM.Quantity}", 
                "Yes", "No");

            if (!confirm) return;

            try
            {
                // Update order status to cancelled
                await _database.UpdateOrderStatusAsync(orderVM.OrderId, OrderStatus.Cancelled);
                
                // Send notification to customer
                var order = await _database.GetOrderByIdAsync(orderVM.OrderId);
                if (order != null)
                {
                    var concessionaire = await _database.GetConcessionaireByIdAsync(order.ConcessionaireId);
                    string storeName = concessionaire?.StoreName ?? "Store";
                    
                    await NotificationService.Instance.SendOrderStatusNotificationAsync(
                        order.CustomerId, 
                        orderVM.OrderId, 
                        OrderStatus.Cancelled,
                        storeName
                    );
                }
                
                await DisplayAlert("Success", "Order has been cancelled\n\nCustomer has been notified.", "OK");
                await LoadOrders();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to cancel order: {ex.Message}", "OK");
            }
        }

        private async void OnViewReceiptClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var orderVM = button?.CommandParameter as ConcessionaireOrderViewModel;

            if (orderVM == null) return;

            // Generate receipt
            string receipt = $"DIGITAL RECEIPT\n" +
                           $"====================\n" +
                           $"Order ID: #{orderVM.OrderId}\n" +
                           $"Date: {orderVM.OrderDate:MMM dd, yyyy hh:mm tt}\n" +
                           $"Customer: {orderVM.CustomerName}\n" +
                           $"====================\n\n" +
                           $"Item: {orderVM.MenuItemName}\n" +
                           $"Quantity: {orderVM.Quantity}\n" +
                           $"Price: PHP {orderVM.Price:F2}\n" +
                           $"====================\n" +
                           $"Payment: {orderVM.PaymentMethod}\n" +
                           $"Status: Completed\n" +
                           $"====================\n" +
                           $"Thank you for your order!";

            await DisplayAlert("Receipt", receipt, "OK");
        }
    }
}