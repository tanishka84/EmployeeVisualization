using Newtonsoft.Json;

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
}