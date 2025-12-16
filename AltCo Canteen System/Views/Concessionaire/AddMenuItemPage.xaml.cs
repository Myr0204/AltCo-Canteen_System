using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class AddMenuItemPage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        private MenuItemModel _editingItem;
        private string _selectedImagePath;

        public AddMenuItemPage(MenuItemModel itemToEdit = null)
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = Preferences.Get("ConcessionaireId", 0);
            _editingItem = itemToEdit;

            if (_editingItem != null)
            {
                LoadItemData();
            }
        }

        private void LoadItemData()
        {
            MenuNameEntry.Text = _editingItem.Name;
            PriceEntry.Text = _editingItem.Price.ToString();
            QuantityEntry.Text = _editingItem.QuantityAvailable.ToString();
            AvailableSwitch.IsToggled = _editingItem.IsAvailable;
            _selectedImagePath = _editingItem.ImagePath;

            if (!string.IsNullOrEmpty(_selectedImagePath) && File.Exists(_selectedImagePath))
            {
                MenuImage.Source = ImageSource.FromFile(_selectedImagePath);
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnSelectImageClicked(object sender, EventArgs e)
        {
            try
            {
                // Ask user: Camera or Gallery?
                string action = await DisplayActionSheet(
                    "Add Food Image",
                    "Cancel",
                    null,
                    "📷 Take Photo",
                    "🖼️ Choose from Gallery");

                FileResult result = null;

                if (action == "📷 Take Photo")
                {
                    if (MediaPicker.Default.IsCaptureSupported)
                    {
                        result = await MediaPicker.Default.CapturePhotoAsync();
                    }
                    else
                    {
                        await DisplayAlert("Not Supported", "Camera is not available", "OK");
                        return;
                    }
                }
                else if (action == "🖼️ Choose from Gallery")
                {
                    result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                    {
                        Title = "Select menu item image"
                    });
                }
                else
                {
                    return;
                }

                if (result != null)
                {
                    var fileName = $"menu_{_concessionaireId}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(result.FileName)}";
                    var newFile = Path.Combine(FileSystem.AppDataDirectory, fileName);

                    using (var stream = await result.OpenReadAsync())
                    using (var newStream = File.OpenWrite(newFile))
                    {
                        await stream.CopyToAsync(newStream);
                    }

                    _selectedImagePath = newFile;
                    MenuImage.Source = ImageSource.FromFile(newFile);

                    await DisplayAlert("Success", "✅ Image uploaded successfully!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to select image: {ex.Message}", "OK");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(MenuNameEntry.Text))
            {
                await DisplayAlert("Error", "Please enter menu name", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PriceEntry.Text) || !decimal.TryParse(PriceEntry.Text, out decimal price))
            {
                await DisplayAlert("Error", "Please enter a valid price", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(QuantityEntry.Text) || !int.TryParse(QuantityEntry.Text, out int quantity))
            {
                await DisplayAlert("Error", "Please enter a valid quantity", "OK");
                return;
            }

            if (string.IsNullOrEmpty(_selectedImagePath))
            {
                bool proceed = await DisplayAlert("No Image", "You haven't selected an image. Continue without image?", "Yes", "No");
                if (!proceed) return;
            }

            var menuItem = _editingItem ?? new MenuItemModel();
            menuItem.ConcessionaireId = _concessionaireId;
            menuItem.Name = MenuNameEntry.Text;
            menuItem.Price = price;
            menuItem.QuantityAvailable = quantity;
            menuItem.IsAvailable = AvailableSwitch.IsToggled && quantity > 0;
            menuItem.ImagePath = _selectedImagePath ?? "placeholder.png";

            await _database.SaveMenuItemAsync(menuItem);
            await DisplayAlert("Success", "Menu Item Saved Successfully!", "OK");
            await Navigation.PopAsync();
        }
    }
}