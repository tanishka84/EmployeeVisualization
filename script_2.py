# 8. Create the main Program.cs file
program_content = '''using EmployeeVisualization.Services;

namespace EmployeeVisualization
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("=== Employee Work Time Visualization ===");
            Console.WriteLine("Starting application...\\n");

            var apiService = new ApiService();
            var dataService = new DataProcessingService();
            var htmlService = new HtmlGenerationService();
            var chartService = new ChartGenerationService();

            try
            {
                // Step 1: Fetch data from API
                Console.WriteLine("Step 1: Fetching time entries from API...");
                var timeEntries = await apiService.GetTimeEntriesAsync();

                if (!timeEntries.Any())
                {
                    Console.WriteLine("No data retrieved from API. Exiting...");
                    return;
                }

                // Step 2: Process the data
                Console.WriteLine("\\nStep 2: Processing time entries...");
                var employees = dataService.ProcessTimeEntries(timeEntries);

                if (!employees.Any())
                {
                    Console.WriteLine("No valid employee data found after processing. Exiting...");
                    return;
                }

                // Display summary
                Console.WriteLine($"\\n=== DATA SUMMARY ===");
                Console.WriteLine($"Total Employees: {employees.Count}");
                Console.WriteLine($"Total Hours: {employees.Sum(e => e.TotalHours):F1}");
                Console.WriteLine($"Average Hours: {employees.Average(e => e.TotalHours):F1}");
                Console.WriteLine($"Employees with < 100 hours: {employees.Count(e => e.IsLowHours)}");

                Console.WriteLine("\\n=== TOP 10 EMPLOYEES BY HOURS ===");
                foreach (var emp in employees.Take(10))
                {
                    var indicator = emp.IsLowHours ? " ⚠️  (Low Hours)" : "";
                    Console.WriteLine($"{emp.Name}: {emp.TotalHours:F2} hours{indicator}");
                }

                // Step 3: Generate HTML table
                Console.WriteLine("\\nStep 3: Generating HTML report...");
                var htmlContent = htmlService.GenerateEmployeeTable(employees);
                await htmlService.SaveHtmlToFile(htmlContent);

                // Step 4: Generate pie chart
                Console.WriteLine("\\nStep 4: Generating pie chart...");
                chartService.GeneratePieChart(employees);

                Console.WriteLine("\\n=== COMPLETION ===");
                Console.WriteLine("✅ HTML table report generated: employee-report.html");
                Console.WriteLine("✅ Pie chart image generated: employee-pie-chart.png");
                Console.WriteLine("\\nBoth files have been saved in the current directory.");
                Console.WriteLine("\\nPress any key to exit...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\\n❌ An error occurred: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine("\\nPress any key to exit...");
                Console.ReadKey();
            }
            finally
            {
                apiService.Dispose();
            }
        }
    }
}'''

project_files['Program.cs'] = program_content

# 9. Create README file
readme_content = '''# Employee Work Time Visualization

A C# console application that fetches employee work time data from a REST API and generates:
1. **HTML Table Report** - Showing employees ordered by total hours worked
2. **Pie Chart Image** - Visual representation of work time distribution

## Features

### Task 2a - HTML Table Visualization
- Fetches data from REST API endpoint
- Displays employees ordered by total time worked (descending)
- Highlights rows for employees with less than 100 hours worked
- Includes summary statistics
- Responsive HTML design with modern styling

### Task 2b - Pie Chart Generation
- Generates PNG image with pie chart visualization
- Shows percentage distribution of work time by employee
- Includes legend with employee names, hours, and percentages
- Summary statistics displayed on the chart
- Professional styling with anti-aliasing

## Requirements

- .NET 8.0 SDK
- Internet connection (to fetch data from API)

## Dependencies

- `Newtonsoft.Json` - For JSON deserialization
- `System.Drawing.Common` - For pie chart generation

## Setup & Running

### Method 1: Using .NET CLI

1. **Clone or download the project files**
2. **Navigate to the project directory**
   ```bash
   cd EmployeeVisualization
   ```

3. **Restore packages**
   ```bash
   dotnet restore
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

### Method 2: Using Visual Studio

1. **Open the `.csproj` file in Visual Studio**
2. **Build the solution** (Ctrl+Shift+B)
3. **Run the application** (F5 or Ctrl+F5)

## Output Files

The application generates two files in the project directory:

1. **`employee-report.html`** - Interactive HTML table with employee data
2. **`employee-pie-chart.png`** - Pie chart visualization (800x600 PNG)

## Project Structure

```
EmployeeVisualization/
├── Models/
│   ├── TimeEntry.cs           # API response model
│   └── EmployeeSummary.cs     # Processed employee data model
├── Services/
│   ├── ApiService.cs          # Handles API communication
│   ├── DataProcessingService.cs # Processes raw time entries
│   ├── HtmlGenerationService.cs # Generates HTML reports
│   └── ChartGenerationService.cs # Creates pie chart images
├── Program.cs                 # Main application entry point
├── EmployeeVisualization.csproj # Project configuration
└── README.md                  # This file
```

## Data Processing Logic

1. **API Data Retrieval**: Fetches time entries from the provided REST endpoint
2. **Data Cleaning**: 
   - Filters out entries without employee names
   - Excludes deleted entries (DeletedOn != null)
   - Handles API data inconsistency (StarTimeUtc vs StartTimeUtc)
3. **Time Calculation**: Computes work hours for each time entry
4. **Aggregation**: Sums total hours per employee
5. **Sorting**: Orders employees by total hours worked (descending)

## Error Handling

- Network connectivity issues
- Invalid API responses
- File I/O operations
- Data parsing errors
- Image generation failures

## Sample Output

### Console Output
```
=== Employee Work Time Visualization ===
Starting application...

Step 1: Fetching time entries from API...
Successfully fetched 3847 time entries

Step 2: Processing time entries...
Processed data for 10 employees

=== DATA SUMMARY ===
Total Employees: 10
Total Hours: 1691.8
Average Hours: 169.2
Employees with < 100 hours: 1

=== TOP 10 EMPLOYEES BY HOURS ===
Patrick Huthinson: 222.00 hours
Abhay Singh: 209.30 hours
Stewart Malachi: 206.63 hours
...

Step 3: Generating HTML report...
HTML report saved to: employee-report.html

Step 4: Generating pie chart...
Pie chart saved to: employee-pie-chart.png

=== COMPLETION ===
✅ HTML table report generated
✅ Pie chart image generated
```

## Technical Implementation Details

### HTML Generation
- Uses StringBuilder for efficient string concatenation
- Implements CSS Grid and Flexbox for responsive design
- Conditional styling for low-hour employees
- Statistical summary dashboard

### Chart Generation
- Uses System.Drawing for graphics rendering
- Implements custom pie chart algorithm
- Color-coded segments with legend
- Anti-aliasing for professional appearance
- Mathematical percentage calculations

### API Integration
- HTTP client with error handling
- JSON deserialization with Newtonsoft.Json
- Handles API response inconsistencies
- Graceful fallback for network issues

## Potential Enhancements

- Export to Excel format
- Multiple chart types (bar, line)
- Date range filtering
- Command-line arguments
- Configuration file support
- Automated report scheduling
- Database storage option
'''

project_files['README.md'] = readme_content

print("Created Program.cs and README.md")
print(f"\\nTotal project files created: {len(project_files)}")
print("\\nFiles:")
for filename in project_files.keys():
    print(f"  - {filename}")