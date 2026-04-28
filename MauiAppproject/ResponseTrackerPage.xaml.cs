using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using MauiAppproject.Models;
using MauiAppproject.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiAppproject
{
    public partial class ResponseTrackerPage : ContentPage
    {
        private ObservableCollection<ResponseTrackerItem> _activeIncidents = new();

        public int ResolvedCount { get; set; } = 12;
        public int ActiveCount { get; set; } = 3;
        public string AvgResponseTime { get; set; } = "8m";
        public int TotalCount { get; set; } = 15;

        public ResponseTrackerPage()
        {
            try
            {
                InitializeComponent();
                BindingContext = this;
                UpdateUI();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] ResponseTrackerPage constructor: {ex}");
            }
        }

        
        private void UpdateUI()
        {
            try
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    bool hasIncidents = _activeIncidents.Count > 0;
                    ActiveIncidentsCollection.IsVisible = hasIncidents;
                    NoIncidentsLayout.IsVisible = !hasIncidents;

                    // Update statistics
                    ActiveCount = _activeIncidents.Count;
                    OnPropertyChanged(nameof(ActiveCount));
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] UpdateUI: {ex}");
            }
        }

        private async void OnBackClicked(object? sender, EventArgs e)
        {
            try
            {
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] OnBackClicked: {ex}");
            }
        }

        private async void OnEmergencyCallClicked(object? sender, EventArgs e)
        {
            await MakeEmergencyCall("911", "Emergency Services");
        }

        private async void OnPoliceCallClicked(object? sender, EventArgs e)
        {
            await MakeEmergencyCall("101", "Police");
        }

        private async void OnFireCallClicked(object? sender, EventArgs e)
        {
            await MakeEmergencyCall("102", "Fire Department");
        }

        private async Task MakeEmergencyCall(string number, string service)
        {
            try
            {
                bool result = await DisplayAlert($"{service}", $"Call {service} at {number}?", "Call", "Cancel");
                if (result)
                {
                    if (PhoneDialer.Default.IsSupported)
                    {
                        PhoneDialer.Default.Open(number);
                    }
                    else
                    {
                        await DisplayAlert("Error", "Phone dialer not supported on this device", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Unable to make call: {ex.Message}", "OK");
            }
        }

        protected override async void OnAppearing()
        {
            try
            {
                base.OnAppearing();
                
                // Load real data from report service
                await LoadRealReportsData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] OnAppearing: {ex}");
            }
        }

        private async Task LoadRealReportsData()
        {
            try
            {
                // Get reports from the production service
                var reports = await ReportServicePro.Instance.GetReportsAsync();
                
                _activeIncidents.Clear();
                
                // Convert active reports to tracker items
                foreach (var report in reports.Where(r => r.Status != "Resolved"))
                {
                    var trackerItem = new ResponseTrackerItem
                    {
                        IncidentType = report.IncidentType,
                        Location = report.Location,
                        ReferenceNumber = report.ReferenceNumber,
                        Status = report.Status,
                        StatusIcon = GetIconForIncidentType(report.IncidentType),
                        ResponseTime = GetRelativeTime(report.SubmittedAt),
                        Progress = GetProgressForStatus(report.Status),
                        StatusColor = report.GetStatusColor(),
                        ProgressColor = report.GetStatusColor(),
                        Report = report,
                        ViewCommand = new Command(async () => await OnViewReport(report)),
                        ShareCommand = new Command(async () => await OnShareReport(report)),
                        CallCommand = new Command(async () => await OnCallEmergency())
                    };
                    
                    _activeIncidents.Add(trackerItem);
                }

                // Update statistics
                TotalCount = reports.Count;
                ResolvedCount = reports.Count(r => r.Status == "Resolved");
                ActiveCount = _activeIncidents.Count;
                
                OnPropertyChanged(nameof(TotalCount));
                OnPropertyChanged(nameof(ResolvedCount));
                OnPropertyChanged(nameof(ActiveCount));

                UpdateUI();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ERROR] LoadRealReportsData: {ex}");
            }
        }

        private string GetIconForIncidentType(string incidentType)
        {
            return incidentType switch
            {
                "Fire" => "🔥",
                "Medical Emergency" => "🚑",
                "Traffic Accident" => "🚗",
                "Crime" => "🚨",
                "Natural Disaster" => "⛈️",
                "Public Safety" => "👮",
                _ => "📋"
            };
        }

        private string GetRelativeTime(DateTime submittedAt)
        {
            var timeSpan = DateTime.Now - submittedAt;
            
            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes} min ago";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours} hour{(timeSpan.TotalHours >= 2 ? "s" : "")} ago";
            
            return $"{(int)timeSpan.TotalDays} day{(timeSpan.TotalDays >= 2 ? "s" : "")} ago";
        }

        private double GetProgressForStatus(string status)
        {
            return status switch
            {
                "Submitted" => 0.1,
                "Acknowledged" => 0.3,
                "In Progress" => 0.6,
                "On Scene" => 0.8,
                "Resolving" => 0.9,
                "Resolved" => 1.0,
                _ => 0.1
            };
        }

        private async Task OnViewReport(IncidentReport report)
        {
            await Navigation.PushAsync(new ReportDetailPage(report));
        }

        private async Task OnShareReport(IncidentReport report)
        {
            try
            {
                var text = $"Incident Report\nType: {report.IncidentType}\nLocation: {report.Location}\nStatus: {report.Status}\nReference: {report.ReferenceNumber}\nSubmitted: {report.SubmittedAt:MMM dd, yyyy HH:mm}";
                await Share.Default.RequestAsync(new ShareTextRequest { Title = "Incident Report", Text = text });
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Unable to share report.", "OK");
            }
        }

        private async Task OnCallEmergency()
        {
            await MakeEmergencyCall("911", "Emergency Services");
        }
    }

    public class ResponseTrackerItem
    {
        public string IncidentType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public string ResponseTime { get; set; } = string.Empty;
        public double Progress { get; set; }
        public string StatusColor { get; set; } = string.Empty;
        public string ProgressColor { get; set; } = string.Empty;
        public IncidentReport Report { get; set; } = null!;
        public ICommand ViewCommand { get; set; } = null!;
        public ICommand ShareCommand { get; set; } = null!;
        public ICommand CallCommand { get; set; } = null!;
    }
}
