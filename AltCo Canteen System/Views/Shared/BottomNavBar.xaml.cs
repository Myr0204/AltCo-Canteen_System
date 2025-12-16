using System;
using Microsoft.Maui.Controls;

namespace AltCo_Canteen_System.Views.Shared
{
    public partial class BottomNavBar : ContentView
    {
        // Optional events consumers can subscribe to
        public event EventHandler? HomeTappedEvent;
        public event EventHandler? FoodTappedEvent;
        public event EventHandler? FavoritesTappedEvent;
        public event EventHandler? OrdersTappedEvent;

        public BottomNavBar()
        {
            InitializeComponent();
            SetActiveTab("Orders"); // Default active tab
        }

        // These methods match the XAML TapGestureRecognizer handlers
        private void OnHomeTapped(object sender, EventArgs e)
        {
            SetActiveTab("Home");
            HomeTappedEvent?.Invoke(this, e);
        }

        private void OnFoodTapped(object sender, EventArgs e)
        {
            SetActiveTab("Food");
            FoodTappedEvent?.Invoke(this, e);
        }

        private void OnFavoritesTapped(object sender, EventArgs e)
        {
            SetActiveTab("Favorites");
            FavoritesTappedEvent?.Invoke(this, e);
        }

        private void OnOrdersTapped(object sender, EventArgs e)
        {
            SetActiveTab("Orders");
            OrdersTappedEvent?.Invoke(this, e);
        }

        private void SetActiveTab(string tabName)
        {
            // Reset all tabs to inactive state
            HomeIcon.Opacity = 0.7;
            HomeLabel.Opacity = 0.7;
            HomeLabel.FontAttributes = FontAttributes.None;

            FoodIcon.Opacity = 0.7;
            FoodLabel.Opacity = 0.7;
            FoodLabel.FontAttributes = FontAttributes.None;

            FavoritesIcon.Opacity = 0.7;
            FavoritesLabel.Opacity = 0.7;
            FavoritesLabel.FontAttributes = FontAttributes.None;

            OrdersIcon.Opacity = 0.7;
            OrdersLabel.Opacity = 0.7;
            OrdersLabel.FontAttributes = FontAttributes.None;

            // Set active tab
            switch (tabName)
            {
                case "Home":
                    HomeIcon.Opacity = 1.0;
                    HomeLabel.Opacity = 1.0;
                    HomeLabel.FontAttributes = FontAttributes.Bold;
                    break;
                case "Food":
                    FoodIcon.Opacity = 1.0;
                    FoodLabel.Opacity = 1.0;
                    FoodLabel.FontAttributes = FontAttributes.Bold;
                    break;
                case "Favorites":
                    FavoritesIcon.Opacity = 1.0;
                    FavoritesLabel.Opacity = 1.0;
                    FavoritesLabel.FontAttributes = FontAttributes.Bold;
                    break;
                case "Orders":
                    OrdersIcon.Opacity = 1.0;
                    OrdersLabel.Opacity = 1.0;
                    OrdersLabel.FontAttributes = FontAttributes.Bold;
                    break;
            }
        }

        // Public method to set active tab from parent pages
        public void SetActive(string tabName)
        {
            SetActiveTab(tabName);
        }
    }
}