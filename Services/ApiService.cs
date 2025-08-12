using EmployeeVisualization.Models;
using Newtonsoft.Json;

namespace EmployeeVisualization.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://rc-vault-fap-live-1.azurewebsites.net/api/gettimeentries?code=vO17RnE8vuzXzPJo5eaLLjXjmRW07law99QTD90zat9FfOQJKKUcgQ==";

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<List<TimeEntry>> GetTimeEntriesAsync()
        {
            try
            {
                Console.WriteLine("Fetching data from API...");
                var response = await _httpClient.GetStringAsync(ApiUrl);
                var timeEntries = JsonConvert.DeserializeObject<List<TimeEntry>>(response) ?? new List<TimeEntry>();
                Console.WriteLine($"Successfully fetched {timeEntries.Count} time entries");
                return timeEntries;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching data: {ex.Message}");
                return new List<TimeEntry>();
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}