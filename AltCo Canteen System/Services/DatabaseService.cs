using SQLite;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;
        private readonly string _dbPath;

        public DatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "altco.db3");
            System.Diagnostics.Debug.WriteLine($"Database path: {_dbPath}");
        }

        private async Task Init()
        {
            try
            {
                if (_database != null)
                    return;

                System.Diagnostics.Debug.WriteLine("Initializing database...");
                _database = new SQLiteAsyncConnection(_dbPath);

                await _database.CreateTableAsync<User>();
                await _database.CreateTableAsync<ConcessionaireModel>();
                await _database.CreateTableAsync<MenuItemModel>();
                await _database.CreateTableAsync<Order>();
                await _database.CreateTableAsync<OrderItem>();
                await _database.CreateTableAsync<Notification>();

                System.Diagnostics.Debug.WriteLine("Database tables created");

                // Create default admin
                var adminExists = await _database.Table<User>()
                    .Where(u => u.Role == UserRole.Admin)
                    .CountAsync() > 0;

                if (!adminExists)
                {
                    System.Diagnostics.Debug.WriteLine("Creating default admin...");
                    await _database.InsertAsync(new User
                    {
                        Username = "admin",
                        Password = "admin123",
                        FullName = "System Admin",
                        Email = "admin@altco.com",
                        Role = UserRole.Admin,
                        CreatedAt = DateTime.Now
                    });
                    System.Diagnostics.Debug.WriteLine("Default admin created");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                throw;
            }
        }

        // USER METHODS
        public async Task<User> LoginAsync(string username, string password)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Username == username && u.Password == password)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                return null;
            }
        }

        public async Task<int> SaveUserAsync(User user)
        {
            try
            {
                await Init();
                if (user.Id != 0)
                    return await _database.UpdateAsync(user);
                else
                {
                    user.CreatedAt = DateTime.Now;
                    return await _database.InsertAsync(user);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save user error: {ex.Message}");
                throw;
            }
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Username == username)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user error: {ex.Message}");
                return null;
            }
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Email == email)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user by email error: {ex.Message}");
                return null;
            }
        }

        public async Task<User> GetUserBySchoolIdAsync(string schoolId)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.SchoolId == schoolId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user by school ID error: {ex.Message}");
                return null;
            }
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            try
            {
                await Init();
                return await _database.Table<User>()
                    .Where(u => u.Id == userId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get user by ID error: {ex.Message}");
                return null;
            }
        }

        // CONCESSIONAIRE METHODS
        public async Task<int> SaveConcessionaireAsync(ConcessionaireModel concessionaire)
        {
            try
            {
                await Init();
                if (concessionaire.Id != 0)
                    return await _database.UpdateAsync(concessionaire);
                else
                {
                    concessionaire.DateCreated = DateTime.Now;
                    return await _database.InsertAsync(concessionaire);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save concessionaire error: {ex.Message}");
                throw;
            }
        }

        public async Task<ConcessionaireModel> LoginConcessionaireAsync(string username, string password)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.Username == username && c.Password == password)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Concessionaire login error: {ex.Message}");
                return null;
            }
        }

        public async Task<ConcessionaireModel> GetConcessionaireByNameAsync(string name)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.ConcessionName == name)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire error: {ex.Message}");
                return null;
            }
        }

        public async Task<ConcessionaireModel> GetConcessionaireByUsernameAsync(string username)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.Username == username)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire by username error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<ConcessionaireModel>> GetAllConcessionairesAsync()
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>().ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get all concessionaires error: {ex.Message}");
                return new List<ConcessionaireModel>();
            }
        }

        public async Task<ConcessionaireModel> GetConcessionaireByIdAsync(int concessionaireId)
        {
            try
            {
                await Init();
                return await _database.Table<ConcessionaireModel>()
                    .Where(c => c.Id == concessionaireId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire by ID error: {ex.Message}");
                return null;
            }
        }

        // MENU ITEM METHODS
        public async Task<int> SaveMenuItemAsync(MenuItemModel item)
        {
            try
            {
                await Init();
                item.UpdatedAt = DateTime.Now;
                if (item.Id != 0)
                    return await _database.UpdateAsync(item);
                else
                {
                    item.CreatedAt = DateTime.Now;
                    item.IsAvailable = item.QuantityAvailable > 0;
                    return await _database.InsertAsync(item);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save menu item error: {ex.Message}");
                throw;
            }
        }

        public async Task<MenuItemModel> GetMenuItemByIdAsync(int menuItemId)
        {
            try
            {
                await Init();
                return await _database.Table<MenuItemModel>()
                    .Where(m => m.Id == menuItemId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get menu item by ID error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<MenuItemModel>> GetMenuItemsByConcessionaireAsync(int concessionaireId)
        {
            try
            {
                await Init();
                return await _database.Table<MenuItemModel>()
                    .Where(m => m.ConcessionaireId == concessionaireId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get menu items error: {ex.Message}");
                return new List<MenuItemModel>();
            }
        }

        public async Task<List<MenuItemModel>> GetAvailableMenuItemsAsync()
        {
            try
            {
                await Init();
                return await _database.Table<MenuItemModel>()
                    .Where(m => m.IsAvailable && m.QuantityAvailable > 0)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get available menu items error: {ex.Message}");
                return new List<MenuItemModel>();
            }
        }

        public async Task<List<MenuItemModel>> GetAllMenuItemsAsync()
        {
            try
            {
                await Init();
                return await _database.Table<MenuItemModel>()
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get all menu items error: {ex.Message}");
                return new List<MenuItemModel>();
            }
        }

        // ORDER METHODS
        public async Task<int> SaveOrderAsync(Order order)
        {
            try
            {
                await Init();
                if (order.Id != 0)
                    return await _database.UpdateAsync(order);
                else
                {
                    order.OrderDate = DateTime.Now;
                    return await _database.InsertAsync(order);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save order error: {ex.Message}");
                throw;
            }
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            try
            {
                await Init();
                return await _database.Table<Order>()
                    .Where(o => o.Id == orderId)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get order by ID error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Order>> GetOrdersByCustomerAsync(int customerId)
        {
            try
            {
                await Init();
                return await _database.Table<Order>()
                    .Where(o => o.CustomerId == customerId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get customer orders error: {ex.Message}");
                return new List<Order>();
            }
        }

        public async Task<List<Order>> GetOrdersByConcessionaireAsync(int concessionaireId)
        {
            try
            {
                await Init();
                return await _database.Table<Order>()
                    .Where(o => o.ConcessionaireId == concessionaireId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get concessionaire orders error: {ex.Message}");
                return new List<Order>();
            }
        }

        public async Task<int> UpdateOrderStatusAsync(int orderId, OrderStatus newStatus)
        {
            try
            {
                await Init();
                var order = await GetOrderByIdAsync(orderId);
                if (order != null)
                {
                    order.Status = newStatus;
                    if (newStatus == OrderStatus.Completed)
                    {
                        order.CompletedDate = DateTime.Now;
                      }
                    return await _database.UpdateAsync(order);
                }
                return 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update order status error: {ex.Message}");
                throw;
            }
        }

        // ORDER ITEM METHODS
        public async Task<int> SaveOrderItemAsync(OrderItem orderItem)
        {
            try
            {
                await Init();
                return await _database.InsertAsync(orderItem);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save order item error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            try
            {
                await Init();
                return await _database.Table<OrderItem>()
                    .Where(oi => oi.OrderId == orderId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get order items error: {ex.Message}");
                return new List<OrderItem>();
            }
        }

        public async Task<bool> UpdateMenuItemStockAsync(int menuItemId, int quantitySold)
        {
            try
            {
                await Init();
                var menuItem = await GetMenuItemByIdAsync(menuItemId);
                if (menuItem != null)
                {
                    menuItem.QuantityAvailable -= quantitySold;
                    if (menuItem.QuantityAvailable <= 0)
                    {
                        menuItem.QuantityAvailable = 0;
                        menuItem.IsAvailable = false;
                    }
                    await _database.UpdateAsync(menuItem);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update menu item stock error: {ex.Message}");
                return false;
            }
        }

        public async Task<int> DeleteConcessionaireAsync(int concessionaireId)
        {
            try
            {
                await Init();
                var concessionaire = await GetConcessionaireByIdAsync(concessionaireId);
                if (concessionaire != null)
                {
                    return await _database.DeleteAsync(concessionaire);
                }
                return 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete concessionaire error: {ex.Message}");
                throw;
            }
        }

        public async Task<int> DeleteMenuItemAsync(int menuItemId)
        {
            try
            {
                await Init();
                var menuItem = await GetMenuItemByIdAsync(menuItemId);
                if (menuItem != null)
                {
                    return await _database.DeleteAsync(menuItem);
                }
                return 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete menu item error: {ex.Message}");
                throw;
            }
        }

        // NOTIFICATION METHODS
        public async Task<int> SaveNotificationAsync(Notification notification)
        {
            try
            {
                await Init();
                notification.CreatedAt = DateTime.Now;
                return await _database.InsertAsync(notification);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Save notification error: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Notification>> GetUnreadNotificationsAsync(int customerId)
        {
            try
            {
                await Init();
                return await _database.Table<Notification>()
                    .Where(n => n.CustomerId == customerId && !n.IsRead)
                    .OrderByDescending(n => n.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get unread notifications error: {ex.Message}");
                return new List<Notification>();
            }
        }

        public async Task<List<Notification>> GetAllNotificationsAsync(int customerId)
        {
            try
            {
                await Init();
                return await _database.Table<Notification>()
                    .Where(n => n.CustomerId == customerId)
                    .OrderByDescending(n => n.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get all notifications error: {ex.Message}");
                return new List<Notification>();
            }
        }

        public async Task<bool> MarkNotificationAsReadAsync(int notificationId)
        {
            try
            {
                await Init();
                var notification = await _database.Table<Notification>()
                    .Where(n => n.Id == notificationId)
                    .FirstOrDefaultAsync();
                
                if (notification != null)
                {
                    notification.IsRead = true;
                    await _database.UpdateAsync(notification);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Mark notification as read error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> MarkAllNotificationsAsReadAsync(int customerId)
        {
            try
            {
                await Init();
                var notifications = await GetUnreadNotificationsAsync(customerId);
                foreach (var notification in notifications)
                {
                    notification.IsRead = true;
                    await _database.UpdateAsync(notification);
                }
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Mark all notifications as read error: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteNotificationAsync(int notificationId)
        {
            try
            {
                await Init();
                var notification = await _database.Table<Notification>()
                    .Where(n => n.Id == notificationId)
                    .FirstOrDefaultAsync();
                
                if (notification != null)
                {
                    await _database.DeleteAsync(notification);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete notification error: {ex.Message}");
                return false;
            }
        }

        // Get frequently ordered items for a customer (top items by order count)
        // Only includes items ordered 3+ times from completed orders
        public async Task<List<MenuItemModel>> GetFrequentlyOrderedItemsAsync(int customerId, int limit = 10)
        {
            try
            {
                await Init();
                
                System.Diagnostics.Debug.WriteLine($"=== GetFrequentlyOrderedItemsAsync ===");
                System.Diagnostics.Debug.WriteLine($"Customer ID: {customerId}, Limit: {limit}");
                
                // Get only COMPLETED orders for this customer
                var customerOrders = await _database.Table<Order>()
                    .Where(o => o.CustomerId == customerId && o.Status == OrderStatus.Completed)
                    .ToListAsync();
                
                System.Diagnostics.Debug.WriteLine($"Found {customerOrders.Count} completed orders for customer {customerId}");
                
                if (!customerOrders.Any())
                {
                    System.Diagnostics.Debug.WriteLine("No completed orders found for this customer");
                    return new List<MenuItemModel>();
                }
                
                var orderIds = customerOrders.Select(o => o.Id).ToList();
                System.Diagnostics.Debug.WriteLine($"Order IDs: {string.Join(", ", orderIds)}");
                
                // Get all order items for these orders
                var allOrderItems = await _database.Table<OrderItem>().ToListAsync();
                System.Diagnostics.Debug.WriteLine($"Total order items in database: {allOrderItems.Count}");
                
                var customerOrderItems = allOrderItems.Where(oi => orderIds.Contains(oi.OrderId)).ToList();
                System.Diagnostics.Debug.WriteLine($"Order items for this customer's completed orders: {customerOrderItems.Count}");
                
                if (!customerOrderItems.Any())
                {
                    System.Diagnostics.Debug.WriteLine("No order items found for this customer's completed orders");
                    return new List<MenuItemModel>();
                }
                
                // Group by menu item ID and count number of ORDERS (not total quantity)
                // An item must appear in at least 3 different completed orders
                var itemOrderCounts = customerOrderItems
                    .GroupBy(oi => oi.MenuItemId)
                    .Select(g => new 
                    { 
                        MenuItemId = g.Key, 
                        OrderCount = g.Count(), // Number of times this item was ordered
                        TotalQuantity = g.Sum(x => x.Quantity) 
                    })
                    .Where(x => x.OrderCount >= 3) // Only items ordered 3+ times
                    .OrderByDescending(x => x.OrderCount)
                    .ThenByDescending(x => x.TotalQuantity)
                    .Take(limit)
                    .ToList();
                
                System.Diagnostics.Debug.WriteLine($"Items ordered 3+ times: {itemOrderCounts.Count}");
                foreach (var item in itemOrderCounts)
                {
                    System.Diagnostics.Debug.WriteLine($"  - MenuItemId {item.MenuItemId}: ordered {item.OrderCount} times (total qty: {item.TotalQuantity})");
                }
                
                // Get the actual menu items
                var result = new List<MenuItemModel>();
                foreach (var item in itemOrderCounts)
                {
                    var menuItem = await GetMenuItemByIdAsync(item.MenuItemId);
                    if (menuItem != null)
                    {
                        System.Diagnostics.Debug.WriteLine($"  ✓ Found menu item: {menuItem.Name}");
                        result.Add(menuItem);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"  ✗ Menu item {item.MenuItemId} not found in database");
                    }
                }
                
                System.Diagnostics.Debug.WriteLine($"Returning {result.Count} frequently ordered items (3+ orders)");
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get frequently ordered items error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                return new List<MenuItemModel>();
            }
        }
    }
}