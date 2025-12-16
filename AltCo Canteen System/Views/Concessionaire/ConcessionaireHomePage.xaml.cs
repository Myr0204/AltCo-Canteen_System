using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class ConcessionaireHomePage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        private List<MenuItemModel> _menuItems;
        private List<MenuItemModel> _allMenuItems; // Store all items for filtering

        public ConcessionaireHomePage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = Preferences.Get("ConcessionaireId", 0);
            _menuItems = new List<MenuItemModel>();
            _allMenuItems = new List<MenuItemModel>();
            LoadConcessionaireData();
            LoadActiveOrdersCount();
        }

        private async void LoadConcessionaireData()
        {
            try
            {
                _allMenuItems = await _database.GetMenuItemsByConcessionaireAsync(_concessionaireId);
                _menuItems = new List<MenuItemModel>(_allMenuItems); // Copy all items initially
                var concessionaire = await _database.GetConcessionaireByNameAsync(
                    Preferences.Get("ConcessionaireName", ""));

                if (concessionaire != null)
                {
                    StoreNameLabel.Text = concessionaire.StoreName.ToUpper();
                    StoreTitleLabel.Text = concessionaire.StoreName;

                    // Load store image if exists
                    if (!string.IsNullOrEmpty(concessionaire.StoreImagePath) && File.Exists(concessionaire.StoreImagePath))
                    {
                        StoreLogoImage.Source = ImageSource.FromFile(concessionaire.StoreImagePath);
                        BannerImage.Source = ImageSource.FromFile(concessionaire.StoreImagePath);
                    }

                    // Load categories if exists
                    if (!string.IsNullOrEmpty(concessionaire.Categories))
                    {
                        StoreCategoriesLabel.Text = concessionaire.Categories;
                    }
                }

                // Update display
                RefreshMenuDisplay();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
            }
        }

        private async void LoadActiveOrdersCount()
        {
            try
            {
                var orders = await _database.GetOrdersByConcessionaireAsync(_concessionaireId);
                var activeOrders = orders.Where(o => o.Status == OrderStatus.Active || 
                                                      o.Status == OrderStatus.Prepping || 
                                                      o.Status == OrderStatus.Serving).ToList();
                
                // Badge removed from UI for cleaner design
                // Active orders count can be shown in orders page
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Load active orders count error: {ex.Message}");
            }
        }

        private Frame CreateMenuItemFrame(MenuItemModel item)
        {
            var frame = new Frame
            {
                Padding = 0,
                CornerRadius = 20,
                HasShadow = true,
                BorderColor = Color.FromArgb("#E0E0E0"),
                BackgroundColor = Colors.White
            };

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) => OnMenuItemTapped(item);
            frame.GestureRecognizers.Add(tapGesture);

            var grid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = 140 },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            // Image with rounded top corners
            var imageFrame = new Frame
            {
                Padding = 0,
                CornerRadius = 20,
                HasShadow = false,
                HeightRequest = 140
            };
            
            var imagePath = item.ImagePath;
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                imagePath = "placeholder.png";
            }

            var image = new Image
            {
                Source = imagePath,
                Aspect = Aspect.AspectFill,
                HeightRequest = 140
            };
            imageFrame.Content = image;
            Grid.SetRow(imageFrame, 0);

            // Name
            var nameLabel = new Label
            {
                Text = item.Name,
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Start,
                TextColor = Color.FromArgb("#333333"),
                Margin = new Thickness(12, 8, 12, 4),
                LineBreakMode = LineBreakMode.TailTruncation
            };
            Grid.SetRow(nameLabel, 1);

            // Price and Edit button
            var infoGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                Margin = new Thickness(12, 0, 12, 10)
            };

            var priceLabel = new Label
            {
                Text = $"PHP {item.Price:F0}",
                FontSize = 14,
                TextColor = Color.FromArgb("#006837"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetColumn(priceLabel, 0);

            var editButton = new Button
            {
                Text = "✏️",
                FontSize = 16,
                BackgroundColor = Color.FromArgb("#FDB91A"),
                TextColor = Colors.White,
                CornerRadius = 10,
                HeightRequest = 35,
                WidthRequest = 35,
                Padding = 0
            };
            editButton.Clicked += (s, e) => OnEditMenuItemClicked(item);
            Grid.SetColumn(editButton, 1);

            infoGrid.Children.Add(priceLabel);
            infoGrid.Children.Add(editButton);
            Grid.SetRow(infoGrid, 2);

            grid.Children.Add(imageFrame);
            grid.Children.Add(nameLabel);
            grid.Children.Add(infoGrid);

            frame.Content = grid;
            return frame;
        }

        private async void OnMenuItemTapped(MenuItemModel item)
        {
            await DisplayAlert(item.Name, $"Price: ₱{item.Price:F2}\nQuantity: {item.QuantityAvailable}\nTap edit button to modify", "OK");
        }

        private async void OnEditMenuItemClicked(MenuItemModel item)
        {
            await Navigation.PushAsync(new AddMenuItemPage(item));
        }

        private async void OnUploadStoreImageClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConcessionaireProfilePage());
        }

        private async void OnAddMenuItemClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddMenuItemPage());
        }

        private async void OnEditMenuClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EditMenuPage());
        }

        private async void OnViewOrdersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ViewOrdersPage());
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            // Already on home page, clear search and refresh data
            SearchEntry.Text = string.Empty;
            LoadConcessionaireData();
            LoadActiveOrdersCount();
        }

        private async void OnOrdersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ViewOrdersPage());
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConcessionaireProfilePage());
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
            if (confirm)
            {
                await LogoutAsync();
            }
        }

        private async Task LogoutAsync()
        {
            Preferences.Clear();
            await Navigation.PopToRootAsync();
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = e.NewTextValue?.Trim().ToLower() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                // Show all items when search is empty
                _menuItems = new List<MenuItemModel>(_allMenuItems);
            }
            else
            {
                // Filter items by name (case-insensitive)
                _menuItems = _allMenuItems
                    .Where(item => item.Name.ToLower().Contains(searchText))
                    .ToList();
            }

            // Refresh the display
            RefreshMenuDisplay();
        }

        private void RefreshMenuDisplay()
        {
            // Update menu count
            MenuCountLabel.Text = $"({_menuItems.Count} items)";

            // Show/hide empty state
            EmptyStateView.IsVisible = _menuItems.Count == 0;

            // Display menu items
            MenuItemsGrid.Children.Clear();
            int row = 0, col = 0;
            foreach (var item in _menuItems)
            {
                var frame = CreateMenuItemFrame(item);
                MenuItemsGrid.Add(frame, col, row);
                col++;
                if (col > 1)
                {
                    col = 0;
                    row++;
                }
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadConcessionaireData();
            LoadActiveOrdersCount();
        }
    }
}