using HelloMauiApp.DTO;
using HelloMauiApp.Services;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace HelloMauiApp;

public partial class MainPage : ContentPage
{
    private readonly DatabaseService _db;
    private void ShowLoader() => LoaderOverlay.IsVisible = true;
    private void HideLoader() => LoaderOverlay.IsVisible = false;

    public MainPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            ShowLoader();
            var username = await _db.GetUsernameAsync();
            WelcomeLabel.Text = $"Welcome {username ?? "Guest"}";

            // Optional: Verify by reading it back
            var savedToken = await SecureStorage.GetAsync("access_token");

            var _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", savedToken);

            _httpClient.DefaultRequestHeaders.Add("x-wp-version", "2.0");

            var request = new
            {
                StartDate = DateTime.UtcNow.AddDays(-180).Date.ToString("MM/dd/yyyy"),
                EndDate = DateTime.UtcNow.Date.ToString("MM/dd/yyyy"),
                EmpId = 1406
            };

            string json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                // Send POST request
                var response = await _httpClient.PostAsync("https://opsapi.workpulse.com/api/complaint/summary", content);


                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error: {error}");
                }

                string responseJson = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<SummaryResponseDto>(responseJson);

                // Now you can bind it to UI
                BindingContext = result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
        finally
        {
            HideLoader();
        }
    }

    private async void OnCardTapped(object sender, EventArgs e)
    {
        if (sender is Frame frame && frame.BindingContext is StatusItem item)
        {
            await Shell.Current.GoToAsync($"{nameof(ComplaintListPage)}?StatusId={item.StatusId}");
        }
    }
}
