using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class StoreMenuPage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        private string _storeName;

        public StoreMenuPage(int concessionaireId, string storeName)
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = concessionaireId;
            _storeName = storeName;

            StoreNameLabel.Text = storeName.ToUpper();
            LoadMenuItems();
        }

        private async void LoadMenuItems()
        {
            var menuItems = await _database.GetMenuItemsByConcessionaireAsync(_concessionaireId);

            MenuItemsGrid.Children.Clear();
            int row = 0, col = 0;

            foreach (var item in menuItems.Where(m => m.IsAvailable))
            {
                var menuFrame = CreateMenuItemCard(item);
                MenuItemsGrid.Add(menuFrame, col, row);

                col++;
                if (col > 1)
                {
                    col = 0;
                    row++;
                }
            }
        }

        private Frame CreateMenuItemCard(MenuItemModel item)
        {
            var frame = new Frame
            {
                Padding = 10,
                CornerRadius = 15,
                HasShadow = true,
                BackgroundColor = Colors.White
            };

            var grid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = 120 },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            // Image - Check if file exists
            var imagePath = item.ImagePath;
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                imagePath = "placeholder.png";
            }

            var image = new Image
            {
                Source = imagePath,
                Aspect = Aspect.AspectFill,
                HeightRequest = 120
            };
            Grid.SetRow(image, 0);

            // Name
            var nameLabel = new Label
            {
                Text = item.Name,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                Margin = new Thickness(5, 5, 5, 0)
            };
            Grid.SetRow(nameLabel, 1);

            // Price and Quantity Row
            var priceQtyGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = 30 },
                    new ColumnDefinition { Width = 30 },
                    new ColumnDefinition { Width = 30 }
                },
                Margin = new Thickness(5, 5, 5, 0)
            };

            var priceLabel = new Label
            {
                Text = item.Price.ToString("F2"),
                FontSize = 16,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#006837"),
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetColumn(priceLabel, 0);

            // Quantity Label
            var quantityLabel = new Label
            {
                Text = "1",
                FontSize = 14,
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetColumn(quantityLabel, 1);

            // Minus Button
            var minusButton = new Button
            {
                Text = "-",
                FontSize = 14,
                BackgroundColor = Color.FromArgb("#E0E0E0"),
                TextColor = Colors.Black,
                HeightRequest = 25,
                WidthRequest = 25,
                CornerRadius = 5,
                Padding = 0
            };
            minusButton.Clicked += (s, e) =>
            {
                int qty = int.Parse(quantityLabel.Text);
                if (qty > 1)
                {
                    quantityLabel.Text = (qty - 1).ToString();
                }
            };
            Grid.SetColumn(minusButton, 2);

            // Plus Button
            var plusButton = new Button
            {
                Text = "+",
                FontSize = 14,
                BackgroundColor = Color.FromArgb("#E0E0E0"),
                TextColor = Colors.Black,
                HeightRequest = 25,
                WidthRequest = 25,
                CornerRadius = 5,
                Padding = 0
            };
            plusButton.Clicked += (s, e) =>
            {
                int qty = int.Parse(quantityLabel.Text);
                if (qty < item.QuantityAvailable)
                {
                    quantityLabel.Text = (qty + 1).ToString();
                }
            };
            Grid.SetColumn(plusButton, 3);

            priceQtyGrid.Children.Add(priceLabel);
            priceQtyGrid.Children.Add(quantityLabel);
            priceQtyGrid.Children.Add(minusButton);
            priceQtyGrid.Children.Add(plusButton);
            Grid.SetRow(priceQtyGrid, 2);

            // Add to Cart Button
            var addButton = new Button
            {
                Text = "Add to Cart",
                BackgroundColor = Color.FromArgb("#006837"),
                TextColor = Colors.White,
                FontSize = 12,
                CornerRadius = 10,
                HeightRequest = 35,
                Margin = new Thickness(5, 5, 5, 5)
            };
            addButton.Clicked += async (s, e) =>
            {
                int quantity = int.Parse(quantityLabel.Text);
                
                // Add to cart using CartService
                var cartItem = new CartItem
                {
                    MenuItemId = item.Id,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = quantity,
                    ImagePath = item.ImagePath,
                    ConcessionaireId = _concessionaireId,
                    IsSelected = false
                };

                CartService.Instance.AddToCart(cartItem);
                
                // Update cart count in preferences
                Preferences.Set("CartItemCount", CartService.Instance.GetCartCount());

                await DisplayAlert("Success", $"{item.Name} x{quantity} added to cart!", "OK");
                
                // Reset quantity to 1
                quantityLabel.Text = "1";
            };
            Grid.SetRow(addButton, 3);

            grid.Children.Add(image);
            grid.Children.Add(nameLabel);
            grid.Children.Add(priceQtyGrid);
            grid.Children.Add(addButton);

            frame.Content = grid;
            return frame;
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}