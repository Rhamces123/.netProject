using MauiAppproject.Models;
using MauiAppproject.Services;
using System.Diagnostics;
using Microsoft.Maui.ApplicationModel;

namespace MauiAppproject
{
    public partial class AlertsPage : ContentPage
    {
        private List<Alert> allAlerts;
        private List<Alert> filteredAlerts;

        public AlertsPage()
        {
            InitializeComponent();
            allAlerts = new List<Alert>();
            filteredAlerts = new List<Alert>();
            AlertService.Instance.AlertsChanged += OnAlertsChanged;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadAlertsAsync();
            // Update current user's location for nearby notifications
            await UpdateCurrentUserLocation();
        }

        protected override void OnDisappearing()
        {
            AlertService.Instance.AlertsChanged -= OnAlertsChanged;
            base.OnDisappearing();
        }

        private async Task UpdateCurrentUserLocation()
        {
            try
            {
                var location = await Geolocation.Default.GetLastKnownLocationAsync();
                if (location != null)
                {
                    // Update user location in AlertService for nearby notifications
                    AlertService.Instance.UpdateUserLocation(
                        "current_user", // In real app, this would be actual user ID
                        "Current User",
                        location.Latitude,
                        location.Longitude
                    );
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage] Error updating location: {ex.Message}");
            }
        }

        private async void OnAlertsChanged(object? sender, EventArgs e)
        {
            await LoadAlertsAsync();
        }

        private async Task LoadAlertsAsync()
        {
            try
            {
                Debug.WriteLine("[AlertsPage] Loading alerts...");
                var alerts = await AlertService.Instance.GetAlertsAsync();
                allAlerts = alerts.ToList();
                filteredAlerts = new List<Alert>(allAlerts);
                UpdateUI();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage ERROR] LoadAlertsAsync: {ex.Message}");
                await DisplayAlert("Error", "Failed to load alerts", "OK");
            }
        }

        private void UpdateUI()
        {
            try
            {
                // Update alert count
                int activeAlerts = filteredAlerts?.Count(a => a.Status == "Active") ?? 0;
                if (AlertCountLabel != null)
                    AlertCountLabel.Text = activeAlerts.ToString();

                // Update empty state
                if (filteredAlerts == null || filteredAlerts.Count == 0)
                {
                    if (AlertsCollectionView != null) AlertsCollectionView.IsVisible = false;
                    if (EmptyStateLayout != null) EmptyStateLayout.IsVisible = true;
                }
                else
                {
                    if (AlertsCollectionView != null)
                    {
                        AlertsCollectionView.IsVisible = true;
                        AlertsCollectionView.ItemsSource = null;
                        AlertsCollectionView.ItemsSource = filteredAlerts;
                    }
                    if (EmptyStateLayout != null) EmptyStateLayout.IsVisible = false;
                }

                // Apply color coding to severity
                ApplySeverityColors();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage ERROR] UpdateUI: {ex.Message}");
            }
        }

        private void ApplySeverityColors()
        {
            // This will be handled by the data template in future updates
        }

        private async void OnAlertTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                if (e.Parameter is Alert alert)
                {
                    Debug.WriteLine($"[AlertsPage] Alert tapped: {alert.Title}");
                    
                    // Build detailed message
                    string message = $"Location: {alert.Location}\n\n" +
                                   $"Description: {alert.Description}\n\n" +
                                   $"Status: {alert.Status}\n" +
                                   $"Severity: {alert.Severity}\n" +
                                   $"Affected: {alert.AffectedPeople} people\n" +
                                   $"Time: {alert.CreatedAt:g}";

                    // Add user report information if applicable
                    if (alert.IsUserReported)
                    {
                        message += $"\n\n--- USER REPORT ---\n" +
                                  $"Reported by: {alert.ReporterName}\n" +
                                  $"Users notified: {alert.NotifiedUsers}";
                    }

                    await DisplayAlert(alert.Title, message, "Close");
                }
                else
                {
                    Debug.WriteLine("[AlertsPage ERROR] Alert tapped but parameter is not an Alert object");
                    await DisplayAlert("Error", "Unable to display alert details", "OK");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage ERROR] OnAlertTapped: {ex.Message}");
                await DisplayAlert("Error", "Failed to show alert details", "OK");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void OnFilterClicked(object sender, EventArgs e)
        {
            // Filter options - show critical, high, medium, low severity
            ShowFilterMenu();
        }

        private async void ShowFilterMenu()
        {
            string action = await DisplayActionSheet(
                "Filter by Severity",
                "Cancel",
                null,
                "Critical",
                "High",
                "Medium",
                "Low",
                "All"
            );

            if (action != null && action != "Cancel")
            {
                FilterByAction(action);
            }
        }

        private void FilterByAction(string action)
        {
            if (action == "All")
            {
                filteredAlerts = new List<Alert>(allAlerts);
            }
            else
            {
                filteredAlerts = allAlerts
                    .Where(a => a.Severity == action)
                    .ToList();
            }

            UpdateUI();
        }

        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            try
            {
                await DisplayAlert("Refreshing", "Fetching latest alerts...", "OK");
                await Task.Delay(800);
                await AlertService.Instance.RefreshAsync();
                await LoadAlertsAsync();
                await DisplayAlert("Success", "Alerts refreshed successfully", "OK");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage ERROR] Refresh: {ex.Message}");
                await DisplayAlert("Error", "Failed to refresh alerts", "OK");
            }
        }

        private async void OnSubscribeClicked(object sender, EventArgs e)
        {
            bool subscribe = await DisplayAlert(
                "Enable Notifications",
                "Receive real-time alerts for emergencies in your area?",
                "Yes",
                "No"
            );

            if (subscribe)
            {
                await DisplayAlert("Subscribed", "You'll now receive emergency notifications", "OK");
            }
        }

        private async void OnReportEmergencyClicked(object sender, EventArgs e)
        {
            try
            {
                await Navigation.PushAsync(new EmergencyReportPage());
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage ERROR] OnReportEmergencyClicked: {ex.Message}");
                await DisplayAlert("Error", "Unable to open emergency reporting", "OK");
            }
        }

        private void OnSearchChanged(object? sender, TextChangedEventArgs e)
        {
            try
            {
                if (allAlerts == null)
                {
                    filteredAlerts = new List<Alert>();
                    UpdateUI();
                    return;
                }

                if (string.IsNullOrWhiteSpace(e.NewTextValue))
                {
                    filteredAlerts = new List<Alert>(allAlerts);
                }
                else
                {
                    string searchTerm = e.NewTextValue.ToLower();
                    filteredAlerts = allAlerts
                        .Where(a =>
                            (a.Title?.ToLower().Contains(searchTerm) ?? false) ||
                            (a.Description?.ToLower().Contains(searchTerm) ?? false) ||
                            (a.Location?.ToLower().Contains(searchTerm) ?? false) ||
                            (a.Category?.ToLower().Contains(searchTerm) ?? false) ||
                            (a.ReporterName?.ToLower().Contains(searchTerm) ?? false)
                        )
                        .ToList();
                }

                UpdateUI();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[AlertsPage ERROR] OnSearchChanged: {ex.Message}");
            }
        }
    }
}
