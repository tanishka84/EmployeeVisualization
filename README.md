# Employee Work Time Visualization - C# Console Application

A complete C# solution for **Task 2** that fetches employee work time data from a REST API and generates:
1. **HTML Table Report** - Showing employees ordered by total hours worked
2. **Pie Chart Image** - Visual representation of work time distribution

## 🚀 Features

### Task 2a - HTML Table Visualization ✅
- Fetches data from REST API endpoint
- Displays employees ordered by total time worked (descending)
- **Highlights rows red for employees with less than 100 hours worked**
- Includes summary statistics and dashboard
- Responsive HTML design with modern styling
- Professional table layout

### Task 2b - Pie Chart Generation ✅
- **Generates PNG image** with pie chart visualization
- Shows percentage distribution of work time by employee
- Includes legend with employee names, hours, and percentages
- Summary statistics displayed on the chart
- Professional styling with anti-aliasing
- **800x600 high-quality PNG output**

## 📋 Requirements

- **.NET 8.0 SDK** (or .NET 6.0+)
- **Internet connection** (to fetch data from API)
- **Windows, macOS, or Linux** (cross-platform)

## 📦 Dependencies

- `Newtonsoft.Json 13.0.3` - For JSON deserialization
- `System.Drawing.Common 8.0.0` - For pie chart generation

## 🔧 Setup & Running

### Method 1: Quick Start (Recommended)

1. **Create a new directory for the project**
   ```bash
   mkdir EmployeeVisualization
   cd EmployeeVisualization
   ```

2. **Download all the provided files** and place them in the directory:
   - `EmployeeVisualization.csproj`
   - `Program.cs`
   - `TimeEntry.cs` (place in Models folder)
   - `EmployeeSummary.cs` (place in Models folder)
   - `ApiService.cs` (place in Services folder)
   - Additional service files (see complete file list below)

3. **Create the folder structure**:
   ```
   EmployeeVisualization/
   ├── Models/
   │   ├── TimeEntry.cs
   │   └── EmployeeSummary.cs
   ├── Services/
   │   ├── ApiService.cs
   │   ├── DataProcessingService.cs
   │   ├── HtmlGenerationService.cs
   │   └── ChartGenerationService.cs
   ├── Program.cs
   └── EmployeeVisualization.csproj
   ```

4. **Restore packages and run**
   ```bash
   dotnet restore
   dotnet run
   ```

### Method 2: Using Visual Studio

1. **Create a new Console Application** in Visual Studio
2. **Replace the default files** with the provided code
3. **Add NuGet packages**:
   - Right-click on Dependencies → Manage NuGet Packages
   - Install `Newtonsoft.Json` and `System.Drawing.Common`
4. **Build and Run** (F5)

## 📁 Complete File Structure

You need to create these files:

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

## 📊 Output Files

The application generates these files in the project directory:

1. **`employee-report.html`** 
   - Interactive HTML table with employee data
   - Red highlighting for employees with <100 hours
   - Summary statistics dashboard
   - Professional styling

2. **`employee-pie-chart.png`**
   - High-quality pie chart visualization (800x600)
   - Color-coded segments for each employee
   - Legend with names, hours, and percentages
   - Summary statistics overlay

## 💻 Sample Console Output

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
John Black: 204.68 hours
Mary Poppins: 182.25 hours
Tim Perkinson: 176.47 hours
Kavvay Verma: 165.72 hours
Rita Alley: 113.60 hours
Raju Sunuwar: 101.02 hours
Tamoy Smith: 90.90 hours ⚠️  (Low Hours)

Step 3: Generating HTML report...
HTML report saved to: employee-report.html

Step 4: Generating pie chart...
Pie chart saved to: employee-pie-chart.png

=== COMPLETION ===
✅ HTML table report generated: employee-report.html
✅ Pie chart image generated: employee-pie-chart.png

Both files have been saved in the current directory.

Press any key to exit...
```

## 🔍 Technical Implementation

### Data Processing Logic
1. **API Data Retrieval**: Fetches time entries from REST endpoint
2. **Data Cleaning**: 
   - Filters out entries without employee names
   - Excludes deleted entries (DeletedOn != null)
   - Handles API data inconsistency (StarTimeUtc vs StartTimeUtc)
3. **Time Calculation**: Computes work hours for each time entry
4. **Aggregation**: Sums total hours per employee
5. **Sorting**: Orders employees by total hours worked (descending)

### HTML Generation
- StringBuilder for efficient string concatenation
- CSS Grid and Flexbox for responsive design
- **Conditional red styling for low-hour employees (<100 hours)**
- Statistical summary dashboard
- Professional table design

### Chart Generation
- System.Drawing for graphics rendering
- Custom pie chart algorithm with percentage calculations
- Color-coded segments with comprehensive legend
- Anti-aliasing for professional appearance
- **PNG output format as required**

## 🛠️ Troubleshooting

### Common Issues:

1. **"System.Drawing.Common is not supported on this platform"**
   - **Windows**: Should work out of the box
   - **Linux**: Install `sudo apt-get install libc6-dev libgdiplus`
   - **macOS**: Install `brew install mono-libgdiplus`

2. **API Connection Issues**
   - Check internet connection
   - Verify firewall settings
   - Try running as administrator

3. **Build Errors**
   - Ensure .NET 8.0 SDK is installed: `dotnet --version`
   - Run `dotnet restore` to restore packages
   - Check file structure matches the expected layout

### Verification Steps:
- Run `dotnet --version` (should show 8.0.x or higher)
- Check that all files are in the correct folders
- Verify internet connectivity
- Ensure no antivirus blocking the executable

## 🎯 Assignment Success Criteria

✅ **Task 2a**: HTML table generation with row highlighting  
✅ **Task 2b**: PNG pie chart image generation  
✅ **API Integration**: Fetches from specified endpoint  
✅ **Data Processing**: Correctly calculates total hours per employee  
✅ **Sorting**: Employees ordered by total time worked  
✅ **Highlighting**: Red rows for employees with <100 hours  
✅ **Chart**: Percentage-based pie chart saved as PNG  

## 📞 Support

If you encounter any issues:
1. Verify all files are in the correct directory structure
2. Ensure .NET SDK is properly installed
3. Check that NuGet packages are restored
4. Verify internet connectivity for API calls

The application is fully self-contained and includes comprehensive error handling and logging for easy debugging.
