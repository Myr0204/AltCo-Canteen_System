using SQLite;

namespace AltCo_Canteen_System.Models
{
    public class Notification
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        
        public int CustomerId { get; set; }
        
        public int OrderId { get; set; }
        
        public string Title { get; set; }
        
        public string Message { get; set; }
        
        public NotificationType Type { get; set; }
        
        public bool IsRead { get; set; }
        
        public DateTime CreatedAt { get; set; }
    }

    public enum NotificationType
    {
        OrderReceived,
        OrderPreparing,
        OrderReady,
        OrderCompleted,
        OrderCancelled,
        General
    }
}
