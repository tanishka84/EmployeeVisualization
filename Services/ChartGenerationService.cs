using EmployeeVisualization.Models;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace EmployeeVisualization.Services
{
    public class ChartGenerationService
    {
        private readonly Color[] _colors = new Color[]
        {
            Color.FromArgb(255, 99, 132),   // Red
            Color.FromArgb(54, 162, 235),   // Blue
            Color.FromArgb(255, 206, 86),   // Yellow
            Color.FromArgb(75, 192, 192),   // Teal
            Color.FromArgb(153, 102, 255),  // Purple
            Color.FromArgb(255, 159, 64),   // Orange
            Color.FromArgb(199, 199, 199),  // Gray
            Color.FromArgb(83, 102, 255),   // Indigo
            Color.FromArgb(255, 99, 255),   // Pink
            Color.FromArgb(99, 255, 132)    // Green
        };

        public void GeneratePieChart(List<EmployeeSummary> employees, string fileName = "employee-pie-chart.png")
        {
            if (!employees.Any())
            {
                Console.WriteLine("No employee data to generate chart");
                return;
            }

            const int width = 800;
            const int height = 600;
            const int chartSize = 300;
            const int chartCenterX = 200;
            const int chartCenterY = height / 2;
            const int legendStartX = 450;
            const int legendStartY = 50;

            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            
            // Enable anti-aliasing for smoother graphics
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // Fill background
            graphics.Clear(Color.White);

            // Draw title
            using var titleFont = new Font("Arial", 16, FontStyle.Bold);
            using var titleBrush = new SolidBrush(Color.Black);
            var title = "Employee Work Time Distribution";
            var titleSize = graphics.MeasureString(title, titleFont);
            graphics.DrawString(title, titleFont, titleBrush, 
                (width - titleSize.Width) / 2, 20);

            // Calculate total hours and percentages
            var totalHours = employees.Sum(e => e.TotalHours);
            var angles = new List<(EmployeeSummary employee, float startAngle, float sweepAngle, Color color)>();

            float currentAngle = 0;
            for (int i = 0; i < employees.Count; i++)
            {
                var employee = employees[i];
                var percentage = (float)(employee.TotalHours / totalHours);
                var sweepAngle = percentage * 360;
                var color = _colors[i % _colors.Length];

                angles.Add((employee, currentAngle, sweepAngle, color));
                currentAngle += sweepAngle;
            }

            // Draw pie chart
            var chartRect = new Rectangle(chartCenterX - chartSize / 2, chartCenterY - chartSize / 2, 
                chartSize, chartSize);

            foreach (var (employee, startAngle, sweepAngle, color) in angles)
            {
                using var brush = new SolidBrush(color);
                graphics.FillPie(brush, chartRect, startAngle, sweepAngle);
                
                // Draw border around each slice
                using var pen = new Pen(Color.White, 2);
                graphics.DrawPie(pen, chartRect, startAngle, sweepAngle);
            }

            // Draw legend
            using var legendFont = new Font("Arial", 10);
            using var legendBrush = new SolidBrush(Color.Black);
            
            int legendY = legendStartY;
            const int legendItemHeight = 25;
            const int colorBoxSize = 15;

            for (int i = 0; i < angles.Count; i++)
            {
                var (employee, _, _, color) = angles[i];
                var percentage = (employee.TotalHours / totalHours) * 100;

                // Draw color box
                using var colorBrush = new SolidBrush(color);
                graphics.FillRectangle(colorBrush, legendStartX, legendY + 2, colorBoxSize, colorBoxSize);
                
                // Draw border around color box
                using var borderPen = new Pen(Color.Black, 1);
                graphics.DrawRectangle(borderPen, legendStartX, legendY + 2, colorBoxSize, colorBoxSize);

                // Draw legend text
                var legendText = $"{employee.Name}: {employee.TotalHours:F1}h ({percentage:F1}%)";
                graphics.DrawString(legendText, legendFont, legendBrush, 
                    legendStartX + colorBoxSize + 10, legendY);

                legendY += legendItemHeight;
            }

            // Draw summary statistics
            using var statsFont = new Font("Arial", 9);
            using var statsBrush = new SolidBrush(Color.DarkGray);
            
            var statsY = height - 80;
            graphics.DrawString($"Total Employees: {employees.Count}", statsFont, statsBrush, 20, statsY);
            graphics.DrawString($"Total Hours: {totalHours:F1}", statsFont, statsBrush, 20, statsY + 15);
            graphics.DrawString($"Average Hours: {totalHours / employees.Count:F1}", statsFont, statsBrush, 20, statsY + 30);
            graphics.DrawString($"Low Hours (<100): {employees.Count(e => e.IsLowHours)}", statsFont, statsBrush, 20, statsY + 45);

            // Save the image
            try
            {
                bitmap.Save(fileName, ImageFormat.Png);
                Console.WriteLine($"Pie chart saved to: {Path.GetFullPath(fileName)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving pie chart: {ex.Message}");
            }
        }
    }
}