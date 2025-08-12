using EmployeeVisualization.Models;
using System.Collections.Generic;
using System.Text;

namespace EmployeeVisualization.Services
{
    public class HtmlGenerationService
    {
        public string GenerateEmployeeTable(List<EmployeeSummary> employees)
        {
            var totalEmployees = employees.Count;
            var totalHours = employees.Sum(e => e.TotalHours);
            var avgHours = totalEmployees > 0 ? totalHours / totalEmployees : 0;
            var lowHoursCount = employees.Count(e => e.IsLowHours);

            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='en'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='UTF-8'>");
            sb.AppendLine("<meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            sb.AppendLine("<title>Employee Work Time Summary</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; background-color: #f5f5f5; }");
            sb.AppendLine(".container { max-width: 800px; margin: 0 auto; background: white; padding: 20px; border-radius: 8px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }");
            sb.AppendLine("h1 { color: #333; text-align: center; margin-bottom: 30px; }");
            sb.AppendLine(".summary { background: #e8f4f8; padding: 10px; border-radius: 4px; margin-bottom: 20px; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            sb.AppendLine("th, td { padding: 12px; text-align: left; border-bottom: 1px solid #ddd; }");
            sb.AppendLine("th { background-color: #f8f9fa; font-weight: bold; color: #495057; }");
            sb.AppendLine("tr:hover { background-color: #f8f9fa; }");
            sb.AppendLine(".low-hours { background-color: #ffebee !important; }");
            sb.AppendLine(".low-hours:hover { background-color: #ffcdd2 !important; }");
            sb.AppendLine(".total-hours { font-weight: bold; color: #28a745; }");
            sb.AppendLine(".low-hours .total-hours { color: #dc3545; }");
            sb.AppendLine(".stats { display: flex; justify-content: space-around; margin-bottom: 20px; }");
            sb.AppendLine(".stat-item { text-align: center; }");
            sb.AppendLine(".stat-number { font-size: 24px; font-weight: bold; color: #007bff; }");
            sb.AppendLine(".stat-label { color: #6c757d; font-size: 14px; }");
            sb.AppendLine("h2.chart-title { text-align: center; margin-top: 40px; }");
            sb.AppendLine(".chart-container { text-align: center; margin-top: 20px; }");
            sb.AppendLine(".chart-container img { max-width: 100%; height: auto; border: 1px solid #ccc; border-radius: 8px; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");
            sb.AppendLine("<h1>Employee Work Time Summary</h1>");
            
            // Summary stats
            sb.AppendLine("<div class='stats'>");
            sb.AppendLine($"<div class='stat-item'><div class='stat-number'>{totalEmployees}</div><div class='stat-label'>Total Employees</div></div>");
            sb.AppendLine($"<div class='stat-item'><div class='stat-number'>{totalHours:F1}</div><div class='stat-label'>Total Hours</div></div>");
            sb.AppendLine($"<div class='stat-item'><div class='stat-number'>{avgHours:F1}</div><div class='stat-label'>Average Hours</div></div>");
            sb.AppendLine($"<div class='stat-item'><div class='stat-number'>{lowHoursCount}</div><div class='stat-label'>Low Hours (&lt;100)</div></div>");
            sb.AppendLine("</div>");

            sb.AppendLine($"<div class='summary'><strong>Loaded employees:</strong> {totalEmployees}</div>");

            // Table
            sb.AppendLine("<table>");
            sb.AppendLine("<thead>");
            sb.AppendLine("<tr><th>Name</th><th>Total Time Worked (hrs)</th></tr>");
            sb.AppendLine("</thead>");
            sb.AppendLine("<tbody>");
            foreach (var emp in employees)
            {
                string lowHoursClass = emp.IsLowHours ? "low-hours" : "";
                sb.AppendLine($"<tr class='{lowHoursClass}'>");
                sb.AppendLine($"<td>{System.Net.WebUtility.HtmlEncode(emp.Name)}</td>");
                sb.AppendLine($"<td class='total-hours'>{emp.TotalHours:F2}</td>");
                sb.AppendLine("</tr>");
            }
            sb.AppendLine("</tbody>");
            sb.AppendLine("</table>");

            // Pie chart section with <img>
            sb.AppendLine("<h2 class='chart-title'>Work Time Distribution</h2>");
            sb.AppendLine("<div class='chart-container'>");
            sb.AppendLine("<img src='employee-pie-chart.png' alt='Employee Work Time Distribution Pie Chart' />");
            sb.AppendLine("</div>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            return sb.ToString();
        }

        public async Task SaveHtmlToFile(string htmlContent, string filePath = "employee-report.html")
        {
            await System.IO.File.WriteAllTextAsync(filePath, htmlContent, Encoding.UTF8);
        }
    }
}
