namespace EmployeeVisualization.Models
{
    public class EmployeeSummary
    {
        public string Name { get; set; } = string.Empty;
        public double TotalHours { get; set; }
        public bool IsLowHours => TotalHours < 100;
    }
}