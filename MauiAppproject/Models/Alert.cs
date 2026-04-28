namespace MauiAppproject.Models
{
    public class Alert
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Severity { get; set; } // Critical, High, Medium, Low
        public string Location { get; set; }
        public double Latitude { get; set; } // GPS coordinates
        public double Longitude { get; set; } // GPS coordinates
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; } // Active, Resolved, Closed
        public int AffectedPeople { get; set; }
        public string Category { get; set; } // Fire, Medical, Accident, Crime, etc.
        public string IconEmoji { get; set; }
        
        // User reporting properties
        public string ReportedBy { get; set; } // User ID or name
        public string ReporterName { get; set; } // Display name of reporter
        public bool IsUserReported { get; set; } // True if reported by user
        public int NotifiedUsers { get; set; } // Count of nearby users notified
        public List<string> NotifiedUserIds { get; set; } = new(); // List of notified user IDs
    }
}
