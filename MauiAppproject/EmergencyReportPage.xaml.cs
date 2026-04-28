using MauiAppproject.Models;
using MauiAppproject.Services;
using System.Collections.ObjectModel;

namespace MauiAppproject
{
    public partial class EmergencyReportPage : ContentPage
    {
        private readonly Dictionary<string, ObservableCollection<string>> _incidentTypes = new();

        public EmergencyReportPage()
        {
            InitializeComponent();
            SetupEmergencyTypes();
            SetupEventHandlers();
        }

        private void SetupEmergencyTypes()
        {
            // Emergency types
            EmergencyTypePicker.Items = new ObservableCollection<string>
            {
                "🔥 Fire",
                "🚗 Traffic Accident", 
                "🚑 Medical Emergency",
                "⚠️ Gas Leak",
                "🚓 Public Safety",
                "🆘 Other Emergency"
            };

            // Fire incidents
            _incidentTypes["🔥 Fire"] = new ObservableCollection<string>
            {
                "🔥 Building Fire",
                "🌳 Forest Fire",
                "🏠 House Fire",
                "🚗 Vehicle Fire",
                "⚡ Electrical Fire",
                "🍳 Kitchen Fire",
                "🏭 Industrial Fire",
                "🎯 Wildfire",
                "🔥 Trash Fire"
            };

            // Traffic accidents
            _incidentTypes["🚗 Traffic Accident"] = new ObservableCollection<string>
            {
                "🚗 Car Collision",
                "🚛 Truck Accident",
                "🏍️ Motorcycle Accident",
                "🚴 Bicycle Accident",
                "🚶 Pedestrian Hit",
                "🚌 Public Transport Accident",
                "🚦 Multi-Vehicle Pileup",
                "🅿️ Parking Lot Accident",
                "🛣️ Highway Accident"
            };

            // Medical emergencies
            _incidentTypes["🚑 Medical Emergency"] = new ObservableCollection<string>
            {
                "🫀 Heart Attack",
                "🧠 Stroke",
                "🩹 Severe Injury",
                "🤰 Pregnancy Emergency",
                "😵 Fainting",
                "🤢 Food Poisoning",
                "🤯 Head Injury",
                "🩺 Allergic Reaction",
                "💊 Drug Overdose",
                "🌡️ High Fever",
                "🦴 Broken Bone",
                "🫁 Difficulty Breathing"
            };

            // Gas leaks
            _incidentTypes["⚠️ Gas Leak"] = new ObservableCollection<string>
            {
                "⛽ Gas Pipeline Leak",
                "🏭 Industrial Gas Leak",
                "🍳 Cooking Gas Leak",
                "⚡ Gas Explosion",
                "🚗 Gas Station Leak",
                "🏢 Building Gas Leak",
                "🥫 Propane Tank Leak",
                "🔥 Gas Fire"
            };

            // Public safety
            _incidentTypes["🚓 Public Safety"] = new ObservableCollection<string>
            {
                "🚓 Crime in Progress",
                "🔪 Assault",
                "💰 Robbery",
                "🏃‍♂️ Pursuit",
                "🚨 Disturbance",
                "🔫 Gun Violence",
                "🚪 Break-in",
                "🚗 Car Theft",
                "👮 Officer Needs Help",
                "🚸 Public Disturbance",
                "🔊 Noise Complaint",
                "🚫 Suspicious Activity"
            };

            // Other emergencies
            _incidentTypes["🆘 Other Emergency"] = new ObservableCollection<string>
            {
                "🌊 Flooding",
                "🌪️ Tornado",
                "⚡ Power Outage",
                "🏢 Building Collapse",
                "💧 Water Main Break",
                "🌋 Natural Disaster",
                "🚨 Security Threat",
                "❄️ Snow Emergency",
                "🌡️ Heat Wave",
                "🌧️ Severe Storm",
                "🏗️ Construction Accident",
                "🚂 Train Accident"
            };

            // Severity levels
            SeverityPicker.Items = new ObservableCollection<string>
            {
                "🔴 Critical",
                "🟠 High",
                "🟡 Medium",
                "🟢 Low"
            };
        }

        private void SetupEventHandlers()
        {
            EmergencyTypePicker.SelectionChanged += OnEmergencyTypeSelected;
            IncidentTypePicker.SelectionChanged += OnIncidentTypeSelected;
            SeverityPicker.SelectionChanged += OnSeveritySelected;
        }

        private void OnEmergencyTypeSelected(object sender, string selectedType)
        {
            if (!string.IsNullOrEmpty(selectedType))
            {
                IncidentFrame.IsVisible = true;
                IncidentTypePicker.Items = _incidentTypes[selectedType];
                IncidentTypePicker.SelectedItem = null;
                IncidentTypePicker.Placeholder = "Select incident type";
                
                // Reset subsequent fields
                SeverityFrame.IsVisible = false;
                DescriptionFrame.IsVisible = false;
                ReportButton.IsVisible = false;
            }
        }

        private void OnIncidentTypeSelected(object sender, string selectedIncident)
        {
            if (!string.IsNullOrEmpty(selectedIncident))
            {
                SeverityFrame.IsVisible = true;
                SeverityPicker.SelectedItem = null;
                SeverityPicker.Placeholder = "Select severity";
                
                // Reset subsequent fields
                DescriptionFrame.IsVisible = false;
                ReportButton.IsVisible = false;
            }
        }

        private void OnSeveritySelected(object sender, string selectedSeverity)
        {
            if (!string.IsNullOrEmpty(selectedSeverity))
            {
                DescriptionFrame.IsVisible = true;
                ReportButton.IsVisible = true;
            }
        }

        private async void OnReportClicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(DescriptionEditor.Text))
                {
                    await DisplayAlert("Required", "Please provide a description of the emergency.", "OK");
                    return;
                }

                // Get current location
                var location = await Geolocation.Default.GetLastKnownLocationAsync();
                if (location == null)
                {
                    await DisplayAlert("Error", "Unable to get your location. Please enable location services.", "OK");
                    return;
                }

                // Create alert
                var alert = new Alert
                {
                    Title = IncidentTypePicker.SelectedItem?.Split(' ')[1] ?? "Emergency",
                    Description = DescriptionEditor.Text,
                    Severity = SeverityPicker.SelectedItem?.Split(' ')[1] ?? "Medium",
                    Location = $"Lat: {location.Latitude:F4}, Lng: {location.Longitude:F4}",
                    Category = EmergencyTypePicker.SelectedItem?.Split(' ')[1] ?? "Other",
                    IconEmoji = IncidentTypePicker.SelectedItem?.Split(' ')[0] ?? "🆘",
                    AffectedPeople = 1
                };

                // Report the emergency
                bool success = await AlertService.Instance.ReportEmergencyAsync(
                    alert,
                    location.Latitude,
                    location.Longitude,
                    "current_user",
                    "Current User"
                );

                if (success)
                {
                    await DisplayAlert(
                        "Emergency Reported",
                        $"Your {IncidentTypePicker.SelectedItem} report has been sent to nearby users.\n\n{alert.NotifiedUsers} users in your area have been notified.",
                        "OK"
                    );
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Error", "Failed to report emergency. Please try again.", "OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[EmergencyReportPage ERROR] OnReportClicked: {ex.Message}");
                await DisplayAlert("Error", "Failed to report emergency", "OK");
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
