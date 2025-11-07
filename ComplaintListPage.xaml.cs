using HelloMauiApp.DTO;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Net.Http.Headers;
using System.Text;

namespace HelloMauiApp
{
    [QueryProperty(nameof(StatusId), nameof(StatusId))]
    public partial class ComplaintListPage : ContentPage
    {
        private void ShowLoader() => LoaderOverlay.IsVisible = true;
        private void HideLoader() => LoaderOverlay.IsVisible = false;
        public int StatusId { get; set; }

        private readonly HttpClient _httpClient = new();
        private int _pageNo = 1;
        private bool _isLoading = false;
        private bool _hasMoreData = true;

        public ObservableCollection<CaseData> Data { get; set; } = new();

        public ComplaintListPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (Data.Count == 0)
                await LoadComplaintsAsync(reset: true);
        }

        private async Task LoadComplaintsAsync(bool reset = false)
        {
            if (_isLoading) return;
            _isLoading = true;

            if (reset)
            {
                _pageNo = 1;
                Data.Clear();
                _hasMoreData = true;
            }
            try
            {
                ShowLoader();
                var token = await SecureStorage.GetAsync("access_token");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
            _httpClient.DefaultRequestHeaders.Remove("x-wp-version");
            _httpClient.DefaultRequestHeaders.Add("x-wp-version", "2.0");

            var caseRequest = new
            {
                PageNo = _pageNo,
                PageSize = 20,
                CaseType = 1,
                SortBy = 1,
                EmpIds = new List<int>(),
                LocationIds = new List<int>(),
                AscSort = false,
                SearchBy = string.Empty,
                AllowDetails = false,
                Status = StatusId,
                FyiOnly = false,
                EscalatedOnly = false,
                StartDate = DateTime.UtcNow.AddDays(-180).ToString("MM/dd/yyyy"),
                EndDate = DateTime.UtcNow.ToString("MM/dd/yyyy")
            };

            var json = JsonConvert.SerializeObject(caseRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("https://opsapi.workpulse.com/api/complaint/CaseList", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"? API Error: {error}");
                _isLoading = false;
                return;
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<CaseResponseDTO>(responseJson);

            if (result?.Data == null || result.Data.Count == 0)
            {
                _hasMoreData = false;
            }
            else
            {
                foreach (var item in result.Data)
                    Data.Add(item);

                _pageNo++;
            }

            _isLoading = false;
            }
            finally
            {
                HideLoader();
            }
        }

        // Triggered when scrolling near bottom
        private async void OnLoadMore(object sender, EventArgs e)
        {
            if (_hasMoreData)
                await LoadComplaintsAsync();
        }
    }
}
