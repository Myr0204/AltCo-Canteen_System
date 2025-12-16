using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CustomerHomePage : ContentPage
    {
        private DatabaseService _database;
        public ObservableCollection<ConcessionaireModel> Concessionaires { get; set; }
        public ObservableCollection<ConcessionaireModel> FilteredConcessionaires { get; set; }
        private bool _isSidebarOpen = false;
        private int _cartItemCount = 0;
        private int _notificationCount = 0;

        // For Food items sample
        public ObservableCollection<MenuItemModel> FoodItems { get; set; }
        public ObservableCollection<MenuItemModel> Recommendations { get; set; }
        public ObservableCollection<FrequentlyOrderedItem> Favorites { get; set; }
        public ObservableCollection<StoreMenuGroup> AllStoreMenus { get; set; }

        public CustomerHomePage()
        {
            try
            {
                InitializeComponent();
                _database = new DatabaseService();
                Concessionaires = new ObservableCollection<ConcessionaireModel>();
                FilteredConcessionaires = new ObservableCollection<ConcessionaireModel>();

                FoodItems = new ObservableCollection<MenuItemModel>();
                Recommendations = new ObservableCollection<MenuItemModel>();
                Favorites = new ObservableCollection<FrequentlyOrderedItem>();
                AllStoreMenus = new ObservableCollection<StoreMenuGroup>();

                // Set binding context to this page
                BindingContext = this;

                SetupSidebar();
                LoadConcessionaires();
                LoadSampleFoodItems();
                LoadRecommendations();
                _ = LoadFrequentlyOrderedItemsAsync(); // Fire and forget for initial load
                UpdateGreeting();
                UpdateCartBadge();
                CheckNotifications();
                
                // Subscribe to notification events
                NotificationService.Instance.NotificationReceived += OnNotificationReceived;

                RecommendationsCollectionView.ItemsSource = Recommendations;
                FavoritesCollectionView.ItemsSource = Favorites;
                AllStoreMenusCollectionView.ItemsSource = AllStoreMenus;

                // Ensure initial tab style
                ResetTabStyles();
                SelectHomeTabVisuals();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing CustomerHomePage: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Show error and navigate back
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Error", "Failed to load home page. Please try logging in again.", "OK");
                    Preferences.Clear();
                    Application.Current.MainPage = new NavigationPage(new RoleSelectionPage());
                });
            }
        }

        private void OnNotificationReceived(object sender, NotificationEventArgs e)
        {
            // Check if this notification is for the current user
            int currentUserId = Preferences.Get("UserId", 0);
            if (e.CustomerId == currentUserId)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    // Update notification badge
                    CheckNotifications();
                    
                    // Show alert
                    await DisplayAlert(e.Notification.Title, e.Notification.Message, "OK");
                });
            }
        }

        private async void LoadSampleFoodItems()
        {
            // Load actual meal items from the database instead of hardcoded sample
            try
            {
                FoodItems.Clear();
                
                // Get all available menu items from all stores
                var availableItems = await _database.GetAvailableMenuItemsAsync();
                
                // Filter for Meal category items and take a few for recommendations
                var mealItems = availableItems
                    .Where(item => !string.IsNullOrEmpty(item.Category) && 
                           item.Category.Equals("Meal", StringComparison.OrdinalIgnoreCase))
                    .Take(5) // Limit to 5 recommendations
                    .ToList();
                
                // Add meal items to the collection
                foreach (var item in mealItems)
                {
                    FoodItems.Add(item);
                }
                
                // If no meals found, you can optionally show a message or load other categories
                if (!FoodItems.Any())
                {
                    System.Diagnostics.Debug.WriteLine("No meal items found in database");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading meal items: {ex.Message}");
            }
        }

        private async void LoadRecommendations()
        {
            // Load meal items for the recommendations section on the home page
            try
            {
                Recommendations.Clear();
                
                // Get all available menu items from all stores
                var availableItems = await _database.GetAvailableMenuItemsAsync();
                
                // Get all meal items from all stores for recommendations
                var mealItems = availableItems
                    .Where(item => !string.IsNullOrEmpty(item.Category) && 
                           item.Category.Equals("Meal", StringComparison.OrdinalIgnoreCase))
                    .ToList();
                
                // Add all meal items to recommendations
                foreach (var item in mealItems)
                {
                    Recommendations.Add(item);
                }
                
                // If no meals found, log it
                if (!Recommendations.Any())
                {
                    System.Diagnostics.Debug.WriteLine("No meal items found for recommendations");
                }
            }   
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading recommendations: {ex.Message}");
            }
        }

        private async Task LoadFrequentlyOrderedItemsAsync()
        {
            try
            {
                Favorites.Clear();
                
                int currentUserId = Preferences.Get("UserId", 0);
                System.Diagnostics.Debug.WriteLine($"=== LoadFrequentlyOrderedItems ===");
                System.Diagnostics.Debug.WriteLine($"Current User ID: {currentUserId}");
                
                if (currentUserId == 0)
                {
                    System.Diagnostics.Debug.WriteLine("No user logged in, cannot load favorites");
                    return;
                }
                
                // Get frequently ordered items from database (3+ completed orders)
                var frequentItems = await _database.GetFrequentlyOrderedItemsAsync(currentUserId, 10);
                System.Diagnostics.Debug.WriteLine($"Frequent items returned (3+ orders): {frequentItems?.Count ?? 0}");
                
                if (frequentItems == null || !frequentItems.Any())
                {
                    System.Diagnostics.Debug.WriteLine("No frequently ordered items found (need 3+ completed orders)");
                    return;
                }
                
                // Get store information for each item
                foreach (var item in frequentItems)
                {
                    System.Diagnostics.Debug.WriteLine($"Processing item: {item.Name} (ID: {item.Id}, ConcessionaireId: {item.ConcessionaireId})");
                    var store = await _database.GetConcessionaireByIdAsync(item.ConcessionaireId);
                    var frequentItem = new FrequentlyOrderedItem
                    {
                        Id = item.Id,
                        ConcessionaireId = item.ConcessionaireId,
                        Name = item.Name,
                        Price = item.Price,
                        QuantityAvailable = item.QuantityAvailable,
                        IsAvailable = item.IsAvailable,
                        ImagePath = string.IsNullOrEmpty(item.ImagePath) || !File.Exists(item.ImagePath)
                            ? "placeholder.png"
                            : item.ImagePath,
                        Category = item.Category,
                        StoreName = store?.StoreName ?? "Unknown Store",
                        OrderCount = 0
                    };
                    
                    Favorites.Add(frequentItem);
                }
                
                System.Diagnostics.Debug.WriteLine($"? Loaded {Favorites.Count} frequently ordered items");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"? Error loading frequently ordered items: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        private void SetupSidebar()
        {
            // Setup sidebar event handlers
            if (SidebarContent != null)
            {
                SidebarContent.MyOrdersClicked += async (s, e) =>
                {
                    await CloseSidebar();
                    await Navigation.PushAsync(new MyOrdersPage());
                };

                SidebarContent.HomeClicked += async (s, e) =>
                {
                    await CloseSidebar();
                    // select home visuals and show dashboard
                    SelectHomeTabVisuals();
                    ShowHome();
                };

                SidebarContent.LogoutClicked += async (s, e) =>
                {
                    await CloseSidebar();
                    bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
                    if (confirm)
                    {
                        // Clear all user preferences
                        Preferences.Clear();
                        
                        // Clear cart as well
                        CartService.Instance.ClearCart();
                        
                        // Navigate to RoleSelectionPage
                        Application.Current.MainPage = new NavigationPage(new RoleSelectionPage());
                    }
                };
            }
        }

        private void UpdateGreeting()
        {
            var currentHour = DateTime.Now.Hour;
            string greeting = "Good Day";
            string subGreeting = "Welcome to AltCo Canteen!";

            if (currentHour < 12)
            {
                greeting = "Good Morning!";
                subGreeting = "Rise and Shine! It's Breakfast Time";
            }
            else if (currentHour < 17)
            {
                greeting = "Good Afternoon!";
                subGreeting = "Time for a delicious lunch!";
            }
            else
            {
                greeting = "Good Evening!";
                subGreeting = "Enjoy your dinner!";
            }

            GreetingLabel.Text = greeting;
            SubGreetingLabel.Text = subGreeting;
        }

        private async void LoadConcessionaires()
        {
            try
            {
                var concessionaires = await _database.GetAllConcessionairesAsync();

                Concessionaires.Clear();
                FilteredConcessionaires.Clear();

                foreach (var c in concessionaires.Where(x => x.IsActive))
                {
                    // Set default image if none exists
                    if (string.IsNullOrEmpty(c.StoreImagePath) || !File.Exists(c.StoreImagePath))
                    {
                        c.StoreImagePath = "store_placeholder.png";
                    }

                    // Set default categories if none exists
                    if (string.IsNullOrEmpty(c.Categories))
                    {
                        c.Categories = "Rice Meals, Snacks, Beverages";
                    }

                    Concessionaires.Add(c);
                    FilteredConcessionaires.Add(c);
                }

                StoresCollectionView.ItemsSource = FilteredConcessionaires;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load stores: {ex.Message}", "OK");
            }
        }

        private void UpdateCartBadge()
        {
            // Get cart count from preferences or database
            _cartItemCount = Preferences.Get("CartItemCount", 0);

            if (_cartItemCount > 0)
            {
                CartBadge.IsVisible = true;
                CartBadgeLabel.Text = _cartItemCount > 9 ? "9+" : _cartItemCount.ToString();
            }
            else
            {
                CartBadge.IsVisible = false;
            }
        }

        private async void CheckNotifications()
        {
            try
            {
                int customerId = Preferences.Get("UserId", 0);
                if (customerId > 0)
                {
                    _notificationCount = await NotificationService.Instance.GetUnreadCountAsync(customerId);
                    
                    if (_notificationCount > 0)
                    {
                        NotificationBadge.IsVisible = true;
                        NotificationBadgeLabel.Text = _notificationCount > 9 ? "9+" : _notificationCount.ToString();
                    }
                    else
                    {
                        NotificationBadge.IsVisible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Check notifications error: {ex.Message}");
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = e.NewTextValue?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                FilteredConcessionaires.Clear();
                foreach (var c in Concessionaires)
                {
                    FilteredConcessionaires.Add(c);
                }
            }
            else
            {
                FilteredConcessionaires.Clear();
                var filtered = Concessionaires.Where(c =>
                    c.StoreName.ToLower().Contains(searchText) ||
                    c.Categories?.ToLower().Contains(searchText) == true);

                foreach (var c in filtered)
                {
                    FilteredConcessionaires.Add(c);
                }
            }
        }

        private async void OnCartClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CartPage());
        }

        private async void OnNotificationClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new NotificationPage());
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await OpenSidebar();
        }

        private async Task OpenSidebar()
        {
            _isSidebarOpen = true;
            SidebarOverlay.IsVisible = true;
            await ProfileSidebar.TranslateTo(0, 0, 250, Easing.CubicOut);
        }

        private async Task CloseSidebar()
        {
            _isSidebarOpen = false;
            await ProfileSidebar.TranslateTo(-280, 0, 250, Easing.CubicIn);
            SidebarOverlay.IsVisible = false;
        }

        private async void OnOverlayTapped(object sender, EventArgs e)
        {
            if (_isSidebarOpen)
            {
                await CloseSidebar();
            }
        }

        private async void OnRiceMealsClicked(object sender, EventArgs e)
        {
            FilteredConcessionaires.Clear();
            var filtered = Concessionaires.Where(c =>
                c.Categories?.ToLower().Contains("rice") == true);

            foreach (var c in filtered)
            {
                FilteredConcessionaires.Add(c);
            }

            if (!FilteredConcessionaires.Any())
            {
                await DisplayAlert("Info", "No stores with rice meals available", "OK");
            }
        }

        private async void OnSnacksClicked(object sender, EventArgs e)
        {
            FilteredConcessionaires.Clear();
            var filtered = Concessionaires.Where(c =>
                c.Categories?.ToLower().Contains("snack") == true);

            foreach (var c in filtered)
            {
                FilteredConcessionaires.Add(c);
            }

            if (!FilteredConcessionaires.Any())
            {
                await DisplayAlert("Info", "No stores with snacks available", "OK");
            }
        }

        private async void OnBeveragesClicked(object sender, EventArgs e)
        {
            FilteredConcessionaires.Clear();
            var filtered = Concessionaires.Where(c =>
                c.Categories?.ToLower().Contains("beverage") == true);

            foreach (var c in filtered)
            {
                FilteredConcessionaires.Add(c);
            }

            if (!FilteredConcessionaires.Any())
            {
                await DisplayAlert("Info", "No stores with beverages available", "OK");
            }
        }

        private async void OnOrderNowClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.CommandParameter is int concessionaireId)
            {
                var concessionaire = Concessionaires.FirstOrDefault(c => c.Id == concessionaireId);
                if (concessionaire != null)
                {
                    await Navigation.PushAsync(new StoreMenuPage(concessionaireId, concessionaire.StoreName));
                }
            }
        }

        // New handler for tappable order frame
        private async void OnOrderNowTapped(object sender, EventArgs e)
        {
            // sender will be the Frame inside the DataTemplate; its BindingContext is the ConcessionaireModel
            var element = sender as VisualElement;
            var concessionaire = element?.BindingContext as ConcessionaireModel;
            if (concessionaire != null)
            {
                await Navigation.PushAsync(new StoreMenuPage(concessionaire.Id, concessionaire.StoreName));
            }
        }

        private async void OnMyOrdersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyOrdersPage());
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            UpdateCartBadge();
            CheckNotifications();
            UpdateGreeting();
            _ = LoadFrequentlyOrderedItemsAsync(); // Fire and forget for refresh
        }

        protected override bool OnBackButtonPressed()
        {
            if (_isSidebarOpen)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await CloseSidebar();
                });
                return true;
            }
            return base.OnBackButtonPressed();
        }

        // Bottom tab helpers
        private void ResetTabStyles()
        {
            // Hide all highlight circles
            TabHomeHighlight.IsVisible = false;
            TabFoodHighlight.IsVisible = false;
            TabFavoritesHighlight.IsVisible = false;
            TabOrdersHighlight.IsVisible = false;
        }

        private void SelectHomeTabVisuals()
        {
            ResetTabStyles();
            TabHomeHighlight.IsVisible = true;
        }

        private void SelectFoodTabVisuals()
        {
            ResetTabStyles();
            TabFoodHighlight.IsVisible = true;
        }

        private void SelectFavoritesTabVisuals()
        {
            ResetTabStyles();
            TabFavoritesHighlight.IsVisible = true;
        }

        private void SelectOrdersTabVisuals()
        {
            ResetTabStyles();
            TabOrdersHighlight.IsVisible = true;
        }

        private void ShowHome()
        {
            HomeContent.IsVisible = true;
            FoodContent.IsVisible = false;
            FavoritesContent.IsVisible = false;
        }

        private void ShowFood()
        {
            HomeContent.IsVisible = false;
            FoodContent.IsVisible = true;
            FavoritesContent.IsVisible = false;
        }

        private async void ShowFavorites()
        {
            HomeContent.IsVisible = false;
            FoodContent.IsVisible = false;
            FavoritesContent.IsVisible = true;

            // Reload favorites when showing the tab
            await LoadFrequentlyOrderedItemsAsync();
            
            // Update visibility after loading completes
            FavoritesEmpty.IsVisible = !Favorites.Any();
            FavoritesCollectionView.IsVisible = Favorites.Any();
            
            System.Diagnostics.Debug.WriteLine($"ShowFavorites - Items: {Favorites.Count}, Empty visible: {FavoritesEmpty.IsVisible}, Collection visible: {FavoritesCollectionView.IsVisible}");
        }

        private void ShowOrders()
        {
            // navigate to MyOrders
            Device.BeginInvokeOnMainThread(async () => await Navigation.PushAsync(new MyOrdersPage()));
        }

        private void OnTabHomeClicked(object sender, EventArgs e)
        {
            SelectHomeTabVisuals();
            ShowHome();
        }

        private void OnTabFoodClicked(object sender, EventArgs e)
        {
            SelectFoodTabVisuals();
            LoadAllStoreMenus();
            ShowFood();
        }

        private void OnTabFavoritesClicked(object sender, EventArgs e)
        {
            SelectFavoritesTabVisuals();
            ShowFavorites();
        }

        private void OnTabOrdersClicked(object sender, EventArgs e)
        {
            SelectOrdersTabVisuals();
            ShowOrders();
        }

        private async void LoadAllStoreMenus()
        {
            try
            {
                AllStoreMenus.Clear();
                
                // Get all available menu items
                var allMenuItems = await _database.GetAvailableMenuItemsAsync();
                var allStores = await _database.GetAllConcessionairesAsync();

                System.Diagnostics.Debug.WriteLine($"=== LoadAllStoreMenus Debug ===");
                System.Diagnostics.Debug.WriteLine($"Total menu items (available): {allMenuItems.Count}");
                System.Diagnostics.Debug.WriteLine($"Total stores: {allStores.Count}");
                System.Diagnostics.Debug.WriteLine($"Active stores: {allStores.Count(s => s.IsActive)}");

                // If no items, check if there are ANY items at all (not just available)
                if (!allMenuItems.Any())
                {
                    var allItemsRegardless = await _database.GetAllMenuItemsAsync();
                    System.Diagnostics.Debug.WriteLine($"Total menu items (all, regardless of availability): {allItemsRegardless?.Count ?? 0}");
                    
                    if (allItemsRegardless != null && allItemsRegardless.Any())
                    {
                        await DisplayAlert("Info", 
                            $"Found {allItemsRegardless.Count} menu items in database, but none are currently available. " +
                            "Items must be marked as available and have quantity > 0.", 
                            "OK");
                        return;
                    }
                }

                // Group menu items by store
                foreach (var store in allStores.Where(s => s.IsActive))
                {
                    var storeItems = allMenuItems
                        .Where(item => item.ConcessionaireId == store.Id)
                        .ToList();

                    System.Diagnostics.Debug.WriteLine($"Store '{store.StoreName}' (ID: {store.Id}) has {storeItems.Count} available items");

                    if (storeItems.Any())
                    {
                        var menuGroup = new StoreMenuGroup
                        {
                            StoreName = store.StoreName,
                            StoreImagePath = string.IsNullOrEmpty(store.StoreImagePath) || !File.Exists(store.StoreImagePath)
                                ? "placeholder.png"
                                : store.StoreImagePath,
                            MenuItemCount = storeItems.Count
                        };

                        foreach (var item in storeItems)
                        {
                            menuGroup.MenuItems.Add(new MenuItemWithStore
                            {
                                Id = item.Id,
                                ConcessionaireId = item.ConcessionaireId,
                                Name = item.Name,
                                Price = item.Price,
                                QuantityAvailable = item.QuantityAvailable,
                                IsAvailable = item.IsAvailable,
                                ImagePath = string.IsNullOrEmpty(item.ImagePath) || !File.Exists(item.ImagePath)
                                    ? "placeholder.png"
                                    : item.ImagePath,
                                Category = item.Category,
                                StoreName = store.StoreName
                            });
                        }

                        AllStoreMenus.Add(menuGroup);
                        System.Diagnostics.Debug.WriteLine($"? Added store group: {menuGroup.StoreName} with {menuGroup.MenuItems.Count} items");
                    }
                }

                System.Diagnostics.Debug.WriteLine($"=== Summary ===");
                System.Diagnostics.Debug.WriteLine($"Total store groups added to AllStoreMenus: {AllStoreMenus.Count}");
                System.Diagnostics.Debug.WriteLine($"AllStoreMenusCollectionView ItemsSource is set: {AllStoreMenusCollectionView.ItemsSource != null}");
                System.Diagnostics.Debug.WriteLine($"===============");

                if (!AllStoreMenus.Any())
                {
                    await DisplayAlert("No Menu Items", 
                        "No menu items are currently available. Please check back later or contact the stores to add their menu items.", 
                        "OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR in LoadAllStoreMenus: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                await DisplayAlert("Error", $"Failed to load menu items: {ex.Message}", "OK");
            }
        }

        private async void OnAddToCartFromAllMenuClicked(object sender, EventArgs e)
        {
            try
            {
                var button = sender as Button;
                var menuItem = button?.CommandParameter as MenuItemWithStore;

                if (menuItem != null)
                {
                    int currentUserId = Preferences.Get("UserId", 0);
                    
                    if (currentUserId == 0)
                    {
                        await DisplayAlert("Error", "Please login to add items to cart", "OK");
                        return;
                    }

                    var cartService = CartService.Instance;
                    var cartItem = new CartItem
                    {
                        MenuItemId = menuItem.Id,
                        Name = menuItem.Name,
                        Price = menuItem.Price,
                        Quantity = 1,
                        ImagePath = menuItem.ImagePath,
                        ConcessionaireId = menuItem.ConcessionaireId,
                        IsSelected = true
                    };
                    
                    cartService.AddToCart(cartItem);
                    UpdateCartBadge();
                    await DisplayAlert("Success", $"{menuItem.Name} added to cart!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to add to cart: {ex.Message}", "OK");
            }
        }

        private async void OnAddToCartFromFavoritesClicked(object sender, EventArgs e)
        {
            try
            {
                var button = sender as Button;
                var menuItem = button?.CommandParameter as FrequentlyOrderedItem;

                if (menuItem != null)
                {
                    int currentUserId = Preferences.Get("UserId", 0);
                    
                    if (currentUserId == 0)
                    {
                        await DisplayAlert("Error", "Please login to add items to cart", "OK");
                        return;
                    }

                    // Check if item is still available
                    var currentItem = await _database.GetMenuItemByIdAsync(menuItem.Id);
                    if (currentItem == null || !currentItem.IsAvailable || currentItem.QuantityAvailable <= 0)
                    {
                        await DisplayAlert("Unavailable", $"{menuItem.Name} is currently unavailable.", "OK");
                        await LoadFrequentlyOrderedItemsAsync(); // Refresh the list
                        return;
                    }

                    var cartService = CartService.Instance;
                    var cartItem = new CartItem
                    {
                        MenuItemId = menuItem.Id,
                        Name = menuItem.Name,
                        Price = menuItem.Price,
                        Quantity = 1,
                        ImagePath = menuItem.ImagePath,
                        ConcessionaireId = menuItem.ConcessionaireId,
                        IsSelected = true
                    };
                    
                    cartService.AddToCart(cartItem);
                    UpdateCartBadge();
                    await DisplayAlert("Success", $"{menuItem.Name} added to cart!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to add to cart: {ex.Message}", "OK");
            }
        }

        // Food item actions
        private async void OnCheckoutSingleClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as MenuItemModel;
            if (item != null)
            {
                var cartItem = new CartItem
                {
                    MenuItemId = item.Id,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = 1,
                    ImagePath = item.ImagePath,
                    ConcessionaireId = item.ConcessionaireId,
                    IsSelected = true
                };

                // Add to cart using CartService
                var cartService = CartService.Instance;
                cartService.AddToCart(cartItem);
                UpdateCartBadge();

                await Navigation.PushAsync(new CheckoutSummaryPage(new List<CartItem> { cartItem }));
            }
        }

        // Category selection: load available menu items filtered by category and show Food view
    }

    // Helper class to include store name with menu item
    public class MenuItemWithStore : MenuItemModel
    {
        public string StoreName { get; set; }
    }

    // Helper class to group menu items by store
    public class StoreMenuGroup
    {
        public string StoreName { get; set; }
        public string StoreImagePath { get; set; }
        public int MenuItemCount { get; set; }
        public ObservableCollection<MenuItemWithStore> MenuItems { get; set; }

        public StoreMenuGroup()
        {
            MenuItems = new ObservableCollection<MenuItemWithStore>();
        }
    }

    // Helper class for frequently ordered items with additional metadata
    public class FrequentlyOrderedItem : MenuItemModel
    {
        public string StoreName { get; set; }
        public int OrderCount { get; set; }
    }
}