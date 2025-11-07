namespace HelloMauiApp;

public partial class DashboardPage : ContentPage
{
    private void ShowLoader() => LoaderOverlay.IsVisible = true;
    private void HideLoader() => LoaderOverlay.IsVisible = false;
    public DashboardPage()
    {
        InitializeComponent();

        try
        {
            ShowLoader();
            if (DeviceInfo.Platform == DevicePlatform.Android)
            {
                MyWebView.Source = "https://opssite.workpulse.com/content/html/apps/complaint/android/releases.html";
            }
            else if (DeviceInfo.Platform == DevicePlatform.iOS)
            {
                MyWebView.Source = "https://opssite.workpulse.com/content/html/apps/complaint/iOS/releases.html";
            }
            else
            {
                MyWebView.Source = "https://opssite.workpulse.com/content/html/apps/complaint/android/releases.html";
            }
        }
        finally
        {
            HideLoader();
        }
    }
}