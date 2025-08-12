using EmployeeVisualization.Services;
using System.Diagnostics;

namespace EmployeeVisualization
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("=== Employee Work Time Visualization ===");
            Console.WriteLine("Starting application...\n");

            var apiService = new ApiService();
            var dataService = new DataProcessingService();
            var htmlService = new HtmlGenerationService();
            var chartService = new ChartGenerationService();

            try
            {
                // 1. Fetch data
                Console.WriteLine("Step 1: Fetching time entries from API...");
                var timeEntries = await apiService.GetTimeEntriesAsync();

                if (!timeEntries.Any())
                {
                    Console.WriteLine("No data retrieved from API. Exiting...");
                    return;
                }

                // 2. Process data
                Console.WriteLine("\nStep 2: Processing time entries...");
                var employees = dataService.ProcessTimeEntries(timeEntries);

                if (!employees.Any())
                {
                    Console.WriteLine("No valid employee data found after processing. Exiting...");
                    return;
                }

                // 3. Summary output
                Console.WriteLine($"\n=== DATA SUMMARY ===");
                Console.WriteLine($"Total Employees: {employees.Count}");
                Console.WriteLine($"Total Hours: {employees.Sum(e => e.TotalHours):F1}");
                Console.WriteLine($"Average Hours: {employees.Average(e => e.TotalHours):F1}");
                Console.WriteLine($"Employees with < 100 hours: {employees.Count(e => e.IsLowHours)}\n");

                // 4. Set paths so both files are in same folder
                string outputDir = Directory.GetCurrentDirectory();
                string htmlPath = Path.Combine(outputDir, "employee-report.html");
                string chartPath = Path.Combine(outputDir, "employee-pie-chart.png");

                // 5. Generate HTML table
                Console.WriteLine("Step 3: Generating HTML report...");
                var htmlContent = htmlService.GenerateEmployeeTable(employees);
                await htmlService.SaveHtmlToFile(htmlContent, htmlPath);

                // 6. Generate pie chart
                Console.WriteLine("Step 4: Generating pie chart...");
                chartService.GeneratePieChart(employees, chartPath);

                Console.WriteLine("\n✅ Reports generated successfully!");
                Console.WriteLine($"HTML Report: {htmlPath}");
                Console.WriteLine($"Pie Chart: {chartPath}");

                // 7. Open HTML in default browser
                try
                {
                    var process = new Process();
                    process.StartInfo = new ProcessStartInfo(htmlPath)
                    {
                        UseShellExecute = true
                    };
                    process.Start();
                    Console.WriteLine("\n📂 Opening report in your default browser...");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Failed to open browser automatically: {ex.Message}");
                }

                Console.WriteLine("\nPress any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.ReadKey();
            }
            finally
            {
                apiService.Dispose();
            }
        }
    }
}
