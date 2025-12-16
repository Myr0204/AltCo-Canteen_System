using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AltCo_Canteen_System.Views.Customer
{
    public class NotificationViewModel : BindableObject
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public NotificationType Type { get; set; }

        public bool IsUnread => !IsRead;

        public bool IsOrderPreparing => Type == NotificationType.OrderPreparing;
        public bool IsOrderReady => Type == NotificationType.OrderReady;
        public bool IsOrderCompleted => Type == NotificationType.OrderCompleted;
        public bool IsOrderReceived => Type == NotificationType.OrderReceived;
        public bool IsOrderCancelled => Type == NotificationType.OrderCancelled;
        public bool IsGeneral => Type == NotificationType.General;

        public string TypeIcon
        {
            get
            {
                return Type switch
                {
                    NotificationType.OrderReceived => "??",
                    NotificationType.OrderPreparing => "??",
                    NotificationType.OrderReady => "??",
                    NotificationType.OrderCompleted => "?",
                    NotificationType.OrderCancelled => "?",
                    _ => "?"
                };
            }
        }

        public Color TypeColor
        {
            get
            {
                return Type switch
                {
                    NotificationType.OrderReceived => Color.FromArgb("#2196F3"),
                    NotificationType.OrderPreparing => Color.FromArgb("#FF9800"),
                    NotificationType.OrderReady => Color.FromArgb("#4CAF50"),
                    NotificationType.OrderCompleted => Color.FromArgb("#006837"),
                    NotificationType.OrderCancelled => Color.FromArgb("#DC3545"),
                    _ => Color.FromArgb("#999999")
                };
            }
        }

        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - CreatedAt;
                
                if (timeSpan.TotalMinutes < 1)
                    return "Just now";
                if (timeSpan.TotalMinutes < 60)
                    return $"{(int)timeSpan.TotalMinutes}m ago";
                if (timeSpan.TotalHours < 24)
                    return $"{(int)timeSpan.TotalHours}h ago";
                if (timeSpan.TotalDays < 7)
                    return $"{(int)timeSpan.TotalDays}d ago";
                
                return CreatedAt.ToString("MMM dd");
            }
        }
    }

    public partial class NotificationPage : ContentPage
    {
        private DatabaseService _database;
        private ObservableCollection<NotificationViewModel> _notifications;

        public NotificationPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _notifications = new ObservableCollection<NotificationViewModel>();
            
            // Add converters
            Resources.Add("ReadBackgroundConverter", new ReadBackgroundConverter());
            
            NotificationsCollectionView.ItemsSource = _notifications;
            LoadNotifications();
        }

        private async Task LoadNotifications()
        {
            try
            {
                int customerId = Preferences.Get("UserId", 0);
                var notifications = await NotificationService.Instance.GetAllNotificationsAsync(customerId);

                _notifications.Clear();
                
                foreach (var notif in notifications)
                {
                    _notifications.Add(new NotificationViewModel
                    {
                        Id = notif.Id,
                        OrderId = notif.OrderId,
                        Title = notif.Title,
                        Message = notif.Message,
                        IsRead = notif.IsRead,
                        CreatedAt = notif.CreatedAt,
                        Type = notif.Type
                    });
                }

                EmptyStateView.IsVisible = _notifications.Count == 0;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load notifications: {ex.Message}", "OK");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnMarkAllReadClicked(object sender, EventArgs e)
        {
            try
            {
                int customerId = Preferences.Get("UserId", 0);
                await NotificationService.Instance.MarkAllAsReadAsync(customerId);
                await LoadNotifications();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to mark as read: {ex.Message}", "OK");
            }
        }

        private async void OnNotificationTapped(object sender, EventArgs e)
        {
            var gesture = sender as TapGestureRecognizer;
            var notifVM = gesture?.CommandParameter as NotificationViewModel;

            if (notifVM == null) return;

            // Mark as read
            if (!notifVM.IsRead)
            {
                await NotificationService.Instance.MarkAsReadAsync(notifVM.Id);
                notifVM.IsRead = true;
            }

            // Navigate to order details
            bool goToOrder = await DisplayAlert(
                notifVM.Title, 
                notifVM.Message + "\n\nWould you like to view this order?", 
                "Yes", "No");

            if (goToOrder)
            {
                await Navigation.PushAsync(new MyOrdersPage());
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadNotifications();
        }
    }

    // Converter for notification read status background
    public class ReadBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isRead)
            {
                return isRead ? Color.FromArgb("#FFFFFF") : Color.FromArgb("#FFF8DC");
            }
            return Color.FromArgb("#FFFFFF");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
