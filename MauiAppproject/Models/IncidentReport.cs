using SQLite;
using System.ComponentModel.DataAnnotations;
using MaxLengthAttr = System.ComponentModel.DataAnnotations.MaxLengthAttribute;

namespace MauiAppproject.Models
{
    [Table("IncidentReports")]
    public class IncidentReport
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull, MaxLengthAttr(100)]
        public string IncidentType { get; set; } = string.Empty;

        [NotNull, MaxLengthAttr(500)]
        public string Location { get; set; } = string.Empty;

        [NotNull]
        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        [NotNull, MaxLengthAttr(50)]
        public string Status { get; set; } = "Submitted"; // Submitted, Acknowledged, In Progress, Resolved

        public int MediaCount { get; set; } = 0;

        [NotNull, MaxLengthAttr(20)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [MaxLengthAttr(10)]
        public string IconEmoji { get; set; } = string.Empty;

        // Store media paths as JSON string for SQLite compatibility
        [MaxLengthAttr(2000)]
        public string MediaPathsJson { get; set; } = string.Empty;

        // Computed property for backward compatibility
        [Ignore]
        public List<string> MediaPaths 
        { 
            get 
            {
                if (string.IsNullOrEmpty(MediaPathsJson))
                    return new List<string>();
                
                try
                {
                    return System.Text.Json.JsonSerializer.Deserialize<List<string>>(MediaPathsJson) ?? new List<string>();
                }
                catch
                {
                    return new List<string>();
                }
            }
            set 
            {
                try
                {
                    MediaPathsJson = System.Text.Json.JsonSerializer.Serialize(value);
                }
                catch
                {
                    MediaPathsJson = string.Empty;
                }
            }
        }

        // Additional fields for better reporting
        [MaxLengthAttr(1000)]
        public string Description { get; set; } = string.Empty;

        [MaxLengthAttr(100)]
        public string ReporterName { get; set; } = string.Empty;

        [MaxLengthAttr(20)]
        public string Severity { get; set; } = "Medium"; // Low, Medium, High

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public IncidentReport()
        {
            SubmittedAt = DateTime.Now;
            Status = "Submitted";
            Severity = "Medium";
            MediaPaths = new List<string>();
        }

        public void SetUpdated()
        {
            UpdatedAt = DateTime.Now;
        }

        public string GetStatusColor()
        {
            return Status switch
            {
                "Submitted" => "#FF9800",    // Orange
                "Acknowledged" => "#2196F3", // Blue
                "In Progress" => "#9C27B0",  // Purple
                "Resolved" => "#4CAF50",     // Green
                _ => "#757575"                // Gray
            };
        }

        public string GetSeverityColor()
        {
            return Severity switch
            {
                "Low" => "#4CAF50",      // Green
                "Medium" => "#FF9800",   // Orange
                "High" => "#F44336",     // Red
                _ => "#757575"            // Gray
            };
        }
    }
}

