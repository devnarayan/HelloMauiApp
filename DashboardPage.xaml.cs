namespace HelloMauiApp;

public partial class DashboardPage : ContentPage
{
	public DashboardPage()
	{
		InitializeComponent();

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
}