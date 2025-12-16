using AltCo_Canteen_System.Models;
using System.Text.Json;

namespace AltCo_Canteen_System.Services
{
    public class CartService
    {
        private const string CartKey = "ShoppingCart";
        private static CartService _instance;
        private List<CartItem> _cartItems;

        public static CartService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new CartService();
                }
                return _instance;
            }
        }

        private CartService()
        {
            _cartItems = LoadCart();
        }

        public List<CartItem> GetCartItems()
        {
            return _cartItems;
        }

        public void AddToCart(CartItem item)
        {
            // Check if item already exists in cart
            var existingItem = _cartItems.FirstOrDefault(i => 
                i.MenuItemId == item.MenuItemId && 
                i.ConcessionaireId == item.ConcessionaireId);

            if (existingItem != null)
            {
                // Update quantity
                existingItem.Quantity += item.Quantity;
            }
            else
            {
                // Add new item
                _cartItems.Add(item);
            }

            SaveCart();
        }

        public void RemoveFromCart(CartItem item)
        {
            _cartItems.Remove(item);
            SaveCart();
        }

        public void RemoveMultiple(List<CartItem> items)
        {
            foreach (var item in items)
            {
                _cartItems.Remove(item);
            }
            SaveCart();
        }

        public void ClearCart()
        {
            _cartItems.Clear();
            SaveCart();
        }

        public int GetCartCount()
        {
            return _cartItems.Sum(i => i.Quantity);
        }

        private void SaveCart()
        {
            try
            {
                var json = JsonSerializer.Serialize(_cartItems);
                Preferences.Set(CartKey, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving cart: {ex.Message}");
            }
        }

        private List<CartItem> LoadCart()
        {
            try
            {
                var json = Preferences.Get(CartKey, string.Empty);
                if (!string.IsNullOrEmpty(json))
                {
                    return JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading cart: {ex.Message}");
            }

            return new List<CartItem>();
        }
    }
}
