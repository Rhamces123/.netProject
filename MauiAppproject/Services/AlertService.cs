using MauiAppproject.Models;
using System.Diagnostics;

namespace MauiAppproject.Services
{
    public class AlertService
    {
        private static readonly Lazy<AlertService> _instance = new(() => new AlertService());
        public static AlertService Instance => _instance.Value;

        private readonly List<Alert> _alerts = new();
        private readonly List<UserLocation> _userLocations = new(); // Track user locations for nearby notifications

        public event EventHandler? AlertsChanged;
        public event EventHandler<Alert>? NewAlertReceived; // For real-time notifications

        private AlertService()
        {
            LoadSampleAlerts();
            LoadSampleUserLocations();
        }

        public Task<IReadOnlyList<Alert>> GetAlertsAsync()
        {
            IReadOnlyList<Alert> result = _alerts
                .OrderByDescending(a => a.CreatedAt)
                .ToList();
            return Task.FromResult(result);
        }

        public Task<int> GetActiveAlertCountAsync()
        {
            var count = _alerts.Count(a => string.Equals(a.Status, "Active", StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(count);
        }

        public Task RefreshAsync()
        {
            Debug.WriteLine("[AlertService] Refresh requested");
            AlertsChanged?.Invoke(this, EventArgs.Empty);
            return Task.CompletedTask;
        }

        // Method for users to report emergencies
        public async Task<bool> ReportEmergencyAsync(Alert newAlert, double reporterLat, double reporterLng, string reporterId, string reporterName)
        {
            try
            {
                // Set user reporting properties
                newAlert.IsUserReported = true;
                newAlert.ReportedBy = reporterId;
                newAlert.ReporterName = reporterName;
                newAlert.Latitude = reporterLat;
                newAlert.Longitude = reporterLng;
                newAlert.CreatedAt = DateTime.Now;
                newAlert.Status = "Active";
                newAlert.Id = _alerts.Count + 1;

                // Add to alerts list
                _alerts.Add(newAlert);

                // Find and notify nearby users
                var nearbyUsers = FindNearbyUsers(reporterLat, reporterLng, 5.0); // 5km radius
                newAlert.NotifiedUsers = nearbyUsers.Count;
                newAlert.NotifiedUserIds = nearbyUsers.Select(u => u.UserId).ToList();

                Debug.WriteLine($"[AlertService] New emergency reported by {reporterName}: {newAlert.Title}");
                Debug.WriteLine($"[AlertService] Notifying {nearbyUsers.Count} nearby users");

                // Trigger events
                AlertsChanged?.Invoke(this, EventArgs.Empty);
                NewAlertReceived?.Invoke(this, newAlert);

                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertService] Error reporting emergency: {ex.Message}");
                return false;
            }
        }

        // Find users within specified radius (in kilometers)
        private List<UserLocation> FindNearbyUsers(double lat, double lng, double radiusKm)
        {
            var nearbyUsers = new List<UserLocation>();

            foreach (var user in _userLocations)
            {
                if (CalculateDistance(lat, lng, user.Latitude, user.Longitude) <= radiusKm)
                {
                    nearbyUsers.Add(user);
                }
            }

            return nearbyUsers;
        }

        // Calculate distance between two coordinates (Haversine formula)
        private double CalculateDistance(double lat1, double lng1, double lat2, double lng2)
        {
            const double R = 6371; // Earth's radius in kilometers
            var dLat = (lat2 - lat1) * Math.PI / 180;
            var dLng = (lng2 - lng1) * Math.PI / 180;
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(lat1 * Math.PI / 180) * Math.Cos(lat2 * Math.PI / 180) *
                    Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        // Update user location (called when user opens map)
        public void UpdateUserLocation(string userId, string userName, double lat, double lng)
        {
            var existingUser = _userLocations.FirstOrDefault(u => u.UserId == userId);
            if (existingUser != null)
            {
                existingUser.Latitude = lat;
                existingUser.Longitude = lng;
                existingUser.LastUpdated = DateTime.Now;
            }
            else
            {
                _userLocations.Add(new UserLocation
                {
                    UserId = userId,
                    UserName = userName,
                    Latitude = lat,
                    Longitude = lng,
                    LastUpdated = DateTime.Now
                });
            }

            Debug.WriteLine($"[AlertService] Updated location for user {userName}: {lat:F4}, {lng:F4}");
        }

        // Get daily rotating severity level
        private string GetDailySeverity()
        {
            var dayOfYear = DateTime.Now.DayOfYear;
            var severityLevels = new[] { "Normal", "Medium", "Critical" };
            return severityLevels[dayOfYear % 3];
        }

        public void LoadSampleAlerts()
        {
            _alerts.Clear();
            
            // Get today's severity level
            var todaySeverity = GetDailySeverity();

            // Mix of official alerts and user reports
            _alerts.AddRange(new List<Alert>
            {
                // User-reported fire emergency
                new Alert
                {
                    Id = 1,
                    Title = "Building Fire Emergency",
                    Description = "Fire spotted on 3rd floor of apartment building. People evacuating. Fire department called.",
                    Severity = todaySeverity,
                    Location = "Sunset Apartments, Unit 305",
                    Latitude = 10.225,
                    Longitude = 123.755,
                    CreatedAt = DateTime.Now.AddMinutes(-10),
                    Status = "Active",
                    AffectedPeople = 50,
                    Category = "Fire",
                    IconEmoji = "🔥",
                    IsUserReported = true,
                    ReportedBy = "user123",
                    ReporterName = "Juan Dela Cruz",
                    NotifiedUsers = 12,
                    NotifiedUserIds = new List<string> { "user124", "user125", "user126", "user127", "user128", "user129", "user130", "user131", "user132", "user133", "user134", "user135" }
                },
                // User-reported accident
                new Alert
                {
                    Id = 2,
                    Title = "Traffic Accident",
                    Description = "Car collision at intersection. One vehicle overturned. Injuries reported. Ambulance needed.",
                    Severity = todaySeverity,
                    Location = "Corner of Magsaysay & Panganiban",
                    Latitude = 10.218,
                    Longitude = 123.748,
                    CreatedAt = DateTime.Now.AddMinutes(-25),
                    Status = "Active",
                    AffectedPeople = 8,
                    Category = "Traffic Accident",
                    IconEmoji = "🚗",
                    IsUserReported = true,
                    ReportedBy = "user456",
                    ReporterName = "Maria Santos",
                    NotifiedUsers = 8,
                    NotifiedUserIds = new List<string> { "user457", "user458", "user459", "user460", "user461", "user462", "user463", "user464" }
                },
                // Official alert
                new Alert
                {
                    Id = 3,
                    Title = "Medical Emergency Response",
                    Description = "Emergency medical services dispatched to reported incident. Multiple patients expected.",
                    Severity = todaySeverity,
                    Location = "Naga City Hospital",
                    Latitude = 10.220,
                    Longitude = 123.750,
                    CreatedAt = DateTime.Now.AddMinutes(-15),
                    Status = "Active",
                    AffectedPeople = 15,
                    Category = "Medical",
                    IconEmoji = "🚑",
                    IsUserReported = false,
                    ReportedBy = "official",
                    ReporterName = "Emergency Services",
                    NotifiedUsers = 0,
                    NotifiedUserIds = new List<string>()
                },
                // User-reported medical emergency
                new Alert
                {
                    Id = 4,
                    Title = "Person Collapsed",
                    Description = "Elderly person collapsed in public area. Unconscious. Need immediate medical assistance.",
                    Severity = todaySeverity,
                    Location = "Plaza Rizal, City Center",
                    Latitude = 10.221,
                    Longitude = 123.751,
                    CreatedAt = DateTime.Now.AddMinutes(-5),
                    Status = "Active",
                    AffectedPeople = 3,
                    Category = "Medical",
                    IconEmoji = "🆘",
                    IsUserReported = true,
                    ReportedBy = "user789",
                    ReporterName = "Pedro Reyes",
                    NotifiedUsers = 6,
                    NotifiedUserIds = new List<string> { "user790", "user791", "user792", "user793", "user794", "user795" }
                },
                // User-reported gas leak
                new Alert
                {
                    Id = 5,
                    Title = "Gas Leak Detected",
                    Description = "Strong gas smell coming from commercial building. Possible leak. Evacuating area.",
                    Severity = todaySeverity,
                    Location = "SM City Naga, Parking Area",
                    Latitude = 10.226,
                    Longitude = 123.756,
                    CreatedAt = DateTime.Now.AddMinutes(-30),
                    Status = "Resolved",
                    AffectedPeople = 25,
                    Category = "Utility",
                    IconEmoji = "⚠️",
                    IsUserReported = true,
                    ReportedBy = "user321",
                    ReporterName = "Ana Martinez",
                    NotifiedUsers = 15,
                    NotifiedUserIds = new List<string> { "user322", "user323", "user324", "user325", "user326", "user327", "user328", "user329", "user330", "user331", "user332", "user333", "user334", "user335", "user336" }
                }
            });

            Debug.WriteLine($"[AlertService] Loaded alerts with daily severity: {todaySeverity}");
            AlertsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void LoadSampleUserLocations()
        {
            _userLocations.Clear();
            
            // Sample user locations for demonstration
            _userLocations.AddRange(new List<UserLocation>
            {
                new UserLocation { UserId = "user124", UserName = "Carlos Tan", Latitude = 10.224, Longitude = 123.754, LastUpdated = DateTime.Now.AddMinutes(-5) },
                new UserLocation { UserId = "user125", UserName = "Liza Wong", Latitude = 10.227, Longitude = 123.756, LastUpdated = DateTime.Now.AddMinutes(-3) },
                new UserLocation { UserId = "user126", UserName = "Roberto Cruz", Latitude = 10.223, Longitude = 123.752, LastUpdated = DateTime.Now.AddMinutes(-8) },
                new UserLocation { UserId = "user127", UserName = "Elena Santos", Latitude = 10.226, Longitude = 123.755, LastUpdated = DateTime.Now.AddMinutes(-2) },
                new UserLocation { UserId = "user128", UserName = "Miguel Reyes", Latitude = 10.225, Longitude = 123.753, LastUpdated = DateTime.Now.AddMinutes(-6) },
                new UserLocation { UserId = "user129", UserName = "Sarah Lee", Latitude = 10.228, Longitude = 123.757, LastUpdated = DateTime.Now.AddMinutes(-4) },
                new UserLocation { UserId = "user130", UserName = "David Chen", Latitude = 10.222, Longitude = 123.751, LastUpdated = DateTime.Now.AddMinutes(-7) },
                new UserLocation { UserId = "user131", UserName = "Grace Kim", Latitude = 10.224, Longitude = 123.754, LastUpdated = DateTime.Now.AddMinutes(-1) },
                new UserLocation { UserId = "user132", UserName = "Antonio Garcia", Latitude = 10.227, Longitude = 123.756, LastUpdated = DateTime.Now.AddMinutes(-5) },
                new UserLocation { UserId = "user133", UserName = "Patricia Lim", Latitude = 10.225, Longitude = 123.753, LastUpdated = DateTime.Now.AddMinutes(-9) },
                new UserLocation { UserId = "user134", UserName = "John Smith", Latitude = 10.226, Longitude = 123.755, LastUpdated = DateTime.Now.AddMinutes(-3) },
                new UserLocation { UserId = "user135", UserName = "Maria Rodriguez", Latitude = 10.223, Longitude = 123.752, LastUpdated = DateTime.Now.AddMinutes(-6) }
            });
        }
    }

    // Helper class to track user locations
    public class UserLocation
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
