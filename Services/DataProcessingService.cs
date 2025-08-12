using EmployeeVisualization.Models;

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
}