using HelloMauiApp.Services;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace HelloMauiApp;

public partial class LoginPage : ContentPage
{
    private readonly DatabaseService _db;
    private void ShowLoader() => LoaderOverlay.IsVisible = true;
    private void HideLoader() => LoaderOverlay.IsVisible = false;


    public LoginPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        UsernameEntry.Text = string.Empty;
    }

    private async void OnSubmitClicked(object sender, EventArgs e)
    {
        string username = UsernameEntry.Text;
        string password = PasswordEntry.Text;
        string assestId = AssetIdEntry.Text;

        if (string.IsNullOrWhiteSpace(username))
        {
            await DisplayAlert("Error", "Please enter a username.", "OK");
            return;
        }
        else if (string.IsNullOrWhiteSpace(password))
        {
            await DisplayAlert("Error", "Please enter a password.", "OK");
            return;
        }
        else if (string.IsNullOrWhiteSpace(assestId))
        {
            await DisplayAlert("Error", "Please enter a asset id.", "OK");
            return;
        }
        try
        {
            ShowLoader();
            var acrValues = "tenant:" + assestId + "," + assestId + "," + username;

            var nvc = new List<KeyValuePair<string, string>>();
            nvc.Add(new KeyValuePair<string, string>("grant_type", "password"));
            nvc.Add(new KeyValuePair<string, string>("username", username));
            nvc.Add(new KeyValuePair<string, string>("password", password));
            nvc.Add(new KeyValuePair<string, string>("scope", "workpulseApi"));
            nvc.Add(new KeyValuePair<string, string>("client_id", "app.WorkpulseDesk"));
            nvc.Add(new KeyValuePair<string, string>("client_secret", "rwVj4Kt6vEFMVWQ2"));
            nvc.Add(new KeyValuePair<string, string>("response_type", "token"));
            nvc.Add(new KeyValuePair<string, string>("acr_values", acrValues));
            var client = new HttpClient();
            var req = new HttpRequestMessage(HttpMethod.Post, "https://opslogin.workpulse.com/core/connect/token") { Content = new FormUrlEncodedContent(nvc) };
            var httpResponse = await client.SendAsync(req);
            if (httpResponse.StatusCode == System.Net.HttpStatusCode.OK && httpResponse.Content != null)
            {
                var result = await httpResponse.Content.ReadAsStringAsync();

                SecureStorage.RemoveAll();
                // Parse JSON to get access_token
                using var jsonDoc = JsonDocument.Parse(result);
                var root = jsonDoc.RootElement;

                // Assuming JSON looks like: { "access_token": "abc123", "expires_in": 3600 }
                string? accessToken = root.GetProperty("access_token").GetString();

                await SecureStorage.SetAsync("access_token", accessToken ?? "");

                await _db.SaveUsernameAsync(username);

                // Navigate into the Shell tabbed HomePage
                Application.Current.MainPage = new AppShell();

                // Optional: ensure Home tab is selected
                await Shell.Current.GoToAsync("//MainPage");

            }
            else
            {
                await DisplayAlert("Error", "The username or password is incorrect.", "OK");
                return;
            }

            await DisplayAlert("Welcome", $"Hello, {username}!", "OK");
        }
        finally
        {
            HideLoader();
        }
    }
}
