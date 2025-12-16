using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class ConcessionaireProfilePage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        private string _selectedImagePath;
        private ConcessionaireModel _concessionaire;

        public ConcessionaireProfilePage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = Preferences.Get("ConcessionaireId", 0);
            LoadConcessionaireData();
        }

        private async void LoadConcessionaireData()
        {
            try
            {
                var concessionaireName = Preferences.Get("ConcessionaireName", "");
                _concessionaire = await _database.GetConcessionaireByNameAsync(concessionaireName);

                if (_concessionaire != null)
                {
                    StoreNameLabel.Text = _concessionaire.StoreName;
                    CategoriesEntry.Text = _concessionaire.Categories ?? "Rice Meals, Snacks, Beverages";
                    DescriptionEditor.Text = _concessionaire.Description ?? "";

                    if (!string.IsNullOrEmpty(_concessionaire.StoreImagePath) && File.Exists(_concessionaire.StoreImagePath))
                    {
                        _selectedImagePath = _concessionaire.StoreImagePath;
                        StoreImage.Source = ImageSource.FromFile(_selectedImagePath);
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnUploadStoreImageClicked(object sender, EventArgs e)
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select Store Image"
                });

                if (result != null)
                {
                    // Save image to app directory with unique filename
                    var fileName = $"store_{_concessionaireId}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(result.FileName)}";
                    var newFile = Path.Combine(FileSystem.AppDataDirectory, fileName);

                    using (var stream = await result.OpenReadAsync())
                    using (var newStream = File.OpenWrite(newFile))
                    {
                        await stream.CopyToAsync(newStream);
                    }

                    _selectedImagePath = newFile;
                    StoreImage.Source = ImageSource.FromFile(newFile);

                    await DisplayAlert("Success", "Image uploaded successfully!", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to upload image: {ex.Message}", "OK");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (_concessionaire == null)
            {
                await DisplayAlert("Error", "Concessionaire data not found", "OK");
                return;
            }

            try
            {
                // Update concessionaire with new data
                _concessionaire.StoreImagePath = _selectedImagePath;
                _concessionaire.Categories = CategoriesEntry.Text;
                _concessionaire.Description = DescriptionEditor.Text;

                await _database.SaveConcessionaireAsync(_concessionaire);

                await DisplayAlert("Success", "Store profile updated successfully!", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to save: {ex.Message}", "OK");
            }
        }
    }
}