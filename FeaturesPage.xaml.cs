namespace HelloMauiApp;

public partial class FeaturesPage : ContentPage
{
	public FeaturesPage()
	{
		InitializeComponent();
	}
    private async void OnTakePhotoClicked(object sender, EventArgs e)
    {
        try
        {
            // Check if the device supports taking photos
            if (MediaPicker.Default.IsCaptureSupported)
            {
                var photo = await MediaPicker.Default.CapturePhotoAsync();

                if (photo != null)
                {
                    // Save to a local path or load into an Image control
                    var stream = await photo.OpenReadAsync();
                    imgPhoto.Source = ImageSource.FromStream(() => stream);
                }
            }
            else
            {
                await DisplayAlert("Error", "Camera not supported on this device.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void OnSelectImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Select an image",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                // Copy the selected image to a temporary location
                using var stream = await result.OpenReadAsync();
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                // Display the image safely
                imgPhoto.Source = ImageSource.FromStream(() => new MemoryStream(memoryStream.ToArray()));
            }
            else
            {
                await DisplayAlert("No selection", "No image was selected.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Unable to pick image: {ex.Message}", "OK");
        }
    }

    private async void OnGetLocationClicked(object sender, EventArgs e)
    {
        try
        {
            var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var location = await Geolocation.GetLocationAsync(request);

            if (location != null)
            {
                lblLatitude.Text = location.Latitude.ToString();
                lblLongitude.Text = location.Longitude.ToString();
            }
            else
            {
                await DisplayAlert("Error", "Unable to get location", "OK");
            }
        }
        catch (FeatureNotSupportedException)
        {
            await DisplayAlert("Error", "Location not supported on this device", "OK");
        }
        catch (FeatureNotEnabledException)
        {
            await DisplayAlert("Error", "Location services not enabled", "OK");
        }
        catch (PermissionException)
        {
            await DisplayAlert("Error", "Location permission denied", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

}