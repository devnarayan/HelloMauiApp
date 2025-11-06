namespace HelloMauiApp;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        // Register LoginPage route for navigation
        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        Routing.RegisterRoute(nameof(ThermopinPage), typeof(ThermopinPage));
        Routing.RegisterRoute(nameof(FeaturesPage), typeof(FeaturesPage));
        Routing.RegisterRoute(nameof(UIComponentsPage), typeof(UIComponentsPage));
        Routing.RegisterRoute(nameof(DashboardPage), typeof(DashboardPage));
        Routing.RegisterRoute(nameof(ComplaintListPage), typeof(ComplaintListPage));
    }
}
