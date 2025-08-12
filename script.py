# Let me create the complete C# solution files for Task 2

# First, let's create the project structure and files
project_files = {}

# 1. Create the .csproj file
csproj_content = '''<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
    <PackageReference Include="System.Drawing.Common" Version="8.0.0" />
  </ItemGroup>

</Project>'''

project_files['EmployeeVisualization.csproj'] = csproj_content

# 2. Create the TimeEntry model
model_content = '''using Newtonsoft.Json;

namespace EmployeeVisualization.Models
{
    public class TimeEntry
    {
        public string? Id { get; set; }
        
        [JsonProperty("EmployeeName")]
        public string? EmployeeName { get; set; }
        
        [JsonProperty("StarTimeUtc")]
        public string? StarTimeUtc { get; set; }
        
        [JsonProperty("StartTimeUtc")]
        public string? StartTimeUtc { get; set; }
        
        [JsonProperty("EndTimeUtc")]
        public string? EndTimeUtc { get; set; }
        
        [JsonProperty("EntryNotes")]
        public string? EntryNotes { get; set; }
        
        [JsonProperty("DeletedOn")]
        public string? DeletedOn { get; set; }
    }
}'''

project_files['Models/TimeEntry.cs'] = model_content

# 3. Create the Employee summary model
employee_model_content = '''namespace EmployeeVisualization.Models
{
    public class EmployeeSummary
    {
        public string Name { get; set; } = string.Empty;
        public double TotalHours { get; set; }
        public bool IsLowHours => TotalHours < 100;
    }
}'''

project_files['Models/EmployeeSummary.cs'] = employee_model_content

# 4. Create the API Service
api_service_content = '''using EmployeeVisualization.Models;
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
}'''

project_files['Services/ApiService.cs'] = api_service_content

# 5. Create the Data Processing Service
data_service_content = '''using EmployeeVisualization.Models;

namespace EmployeeVisualization.Services
{
    public class DataProcessingService
    {
        public List<EmployeeSummary> ProcessTimeEntries(List<TimeEntry> timeEntries)
        {
            var employeeHours = new Dictionary<string, double>();

            foreach (var entry in timeEntries)
            {
                // Skip entries without employee name or that are deleted
                if (string.IsNullOrEmpty(entry.EmployeeName) || !string.IsNullOrEmpty(entry.DeletedOn))
                    continue;

                // Handle both StartTimeUtc and StarTimeUtc (typo in API data)
                var startTimeStr = entry.StartTimeUtc ?? entry.StarTimeUtc;
                var endTimeStr = entry.EndTimeUtc;

                if (string.IsNullOrEmpty(startTimeStr) || string.IsNullOrEmpty(endTimeStr))
                    continue;

                if (DateTime.TryParse(startTimeStr, out var startTime) && 
                    DateTime.TryParse(endTimeStr, out var endTime))
                {
                    var hours = (endTime - startTime).TotalHours;
                    
                    // Only count positive hours
                    if (hours > 0)
                    {
                        if (!employeeHours.ContainsKey(entry.EmployeeName))
                            employeeHours[entry.EmployeeName] = 0;

                        employeeHours[entry.EmployeeName] += hours;
                    }
                }
            }

            // Convert to EmployeeSummary list and sort by total hours (descending)
            var result = employeeHours
                .Select(kvp => new EmployeeSummary 
                { 
                    Name = kvp.Key, 
                    TotalHours = Math.Round(kvp.Value, 2) 
                })
                .OrderByDescending(e => e.TotalHours)
                .ToList();

            Console.WriteLine($"Processed data for {result.Count} employees");
            return result;
        }
    }
}'''

project_files['Services/DataProcessingService.cs'] = data_service_content

print("Created the basic project structure and service files")