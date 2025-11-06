using HelloMauiApp.Services;

namespace HelloMauiApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "local.db3");
        var db = new DatabaseService(dbPath);

        return new Window(new NavigationPage(new LoginPage(db)));
    }
}