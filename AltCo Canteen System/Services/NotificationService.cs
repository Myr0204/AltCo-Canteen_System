using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Services
{
    public class NotificationService
    {
        private static NotificationService _instance;
        private DatabaseService _database;
        
        // Event to notify UI of new notifications
        public event EventHandler<NotificationEventArgs> NotificationReceived;

        private NotificationService()
        {
            _database = new DatabaseService();
        }

        public static NotificationService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new NotificationService();
                }
                return _instance;
            }
        }

        /// <summary>
        /// Create and send a notification to a customer
        /// </summary>
        public async Task<bool> SendOrderStatusNotificationAsync(int customerId, int orderId, OrderStatus newStatus, string storeName = "")
        {
            try
            {
                var notification = CreateOrderNotification(customerId, orderId, newStatus, storeName);
                
                // Save notification to database
                await _database.SaveNotificationAsync(notification);
                
                // Raise event for real-time UI update
                NotificationReceived?.Invoke(this, new NotificationEventArgs 
                { 
                    Notification = notification,
                    CustomerId = customerId
                });
                
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Send notification error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Create notification based on order status
        /// </summary>
        private Notification CreateOrderNotification(int customerId, int orderId, OrderStatus status, string storeName)
        {
            string title = "";
            string message = "";
            NotificationType type = NotificationType.General;

            switch (status)
            {
                case OrderStatus.Active:
                    title = "Order Received!";
                    message = $"Your order from {storeName} has been received and is being processed.";
                    type = NotificationType.OrderReceived;
                    break;

                case OrderStatus.Prepping:
                    title = "Order is Being Prepared";
                    message = $"Great news! {storeName} is now preparing your order.";
                    type = NotificationType.OrderPreparing;
                    break;

                case OrderStatus.Serving:
                    title = "Order Ready for Pickup!";
                    message = $"Your order from {storeName} is ready! Please proceed to the counter.";
                    type = NotificationType.OrderReady;
                    break;

                case OrderStatus.Completed:
                    title = "Order Completed";
                    message = $"Thank you! Your order from {storeName} has been completed.";
                    type = NotificationType.OrderCompleted;
                    break;

                case OrderStatus.Cancelled:
                    title = "Order Cancelled";
                    message = $"Your order from {storeName} has been cancelled. Please contact the store for details.";
                    type = NotificationType.OrderCancelled;
                    break;
            }

            return new Notification
            {
                CustomerId = customerId,
                OrderId = orderId,
                Title = title,
                Message = message,
                Type = type,
                IsRead = false,
                CreatedAt = DateTime.Now
            };
        }

        /// <summary>
        /// Get unread notifications for a customer
        /// </summary>
        public async Task<List<Notification>> GetUnreadNotificationsAsync(int customerId)
        {
            return await _database.GetUnreadNotificationsAsync(customerId);
        }

        /// <summary>
        /// Get all notifications for a customer
        /// </summary>
        public async Task<List<Notification>> GetAllNotificationsAsync(int customerId)
        {
            return await _database.GetAllNotificationsAsync(customerId);
        }

        /// <summary>
        /// Mark notification as read
        /// </summary>
        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            return await _database.MarkNotificationAsReadAsync(notificationId);
        }

        /// <summary>
        /// Mark all notifications as read for a customer
        /// </summary>
        public async Task<bool> MarkAllAsReadAsync(int customerId)
        {
            return await _database.MarkAllNotificationsAsReadAsync(customerId);
        }

        /// <summary>
        /// Get unread notification count
        /// </summary>
        public async Task<int> GetUnreadCountAsync(int customerId)
        {
            var unread = await GetUnreadNotificationsAsync(customerId);
            return unread.Count;
        }

        /// <summary>
        /// Delete notification
        /// </summary>
        public async Task<bool> DeleteNotificationAsync(int notificationId)
        {
            return await _database.DeleteNotificationAsync(notificationId);
        }
    }

    /// <summary>
    /// Event args for notification events
    /// </summary>
    public class NotificationEventArgs : EventArgs
    {
        public Notification Notification { get; set; }
        public int CustomerId { get; set; }
    }
}
