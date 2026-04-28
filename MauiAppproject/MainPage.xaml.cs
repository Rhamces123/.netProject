using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using MauiAppproject.Services;
using System.Diagnostics;

namespace MauiAppproject
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            AlertService.Instance.AlertsChanged += OnAlertsChanged;
            await RefreshAlertsBadgeAsync();
            await RefreshDisasterStatusAsync();
        }

        protected override void OnDisappearing()
        {
            AlertService.Instance.AlertsChanged -= OnAlertsChanged;
            base.OnDisappearing();
        }

        private async void OnAlertsChanged(object? sender, EventArgs e)
        {
            await RefreshAlertsBadgeAsync();
            await RefreshDisasterStatusAsync();
        }

        private async Task RefreshDisasterStatusAsync()
        {
            try
            {
                var alerts = await AlertService.Instance.GetAlertsAsync();
                var activeAlerts = alerts.Where(a => string.Equals(a.Status, "Active", StringComparison.OrdinalIgnoreCase)).ToList();

                var now = DateTime.Now;
                var updatedAt = activeAlerts.FirstOrDefault()?.CreatedAt ?? now;

                string level;
                string subtitle;
                string icon;
                Color bannerBg;
                Color iconBg;
                Color titleColor;
                Color subtitleColor;
                Color updatedColor;
                Color refreshColor;

                if (activeAlerts.Any(a => string.Equals(a.Severity, "Critical", StringComparison.OrdinalIgnoreCase)))
                {
                    level = "Danger";
                    subtitle = "Critical alert active. Follow official instructions.";
                    icon = "!";
                    bannerBg = Color.FromArgb("#FFEBEE");
                    iconBg = Color.FromArgb("#D32F2F");
                    titleColor = Color.FromArgb("#B71C1C");
                    subtitleColor = Color.FromArgb("#C62828");
                    updatedColor = Color.FromArgb("#C62828");
                    refreshColor = Color.FromArgb("#C62828");
                }
                else if (activeAlerts.Any(a => string.Equals(a.Severity, "High", StringComparison.OrdinalIgnoreCase)))
                {
                    level = "Danger";
                    subtitle = "High risk alert active. Stay alert and prepare to act.";
                    icon = "!";
                    bannerBg = Color.FromArgb("#FFEBEE");
                    iconBg = Color.FromArgb("#D32F2F");
                    titleColor = Color.FromArgb("#B71C1C");
                    subtitleColor = Color.FromArgb("#C62828");
                    updatedColor = Color.FromArgb("#C62828");
                    refreshColor = Color.FromArgb("#C62828");
                }
                else if (activeAlerts.Any(a => string.Equals(a.Severity, "Medium", StringComparison.OrdinalIgnoreCase)))
                {
                    level = "Warning";
                    subtitle = "Potential hazard detected. Monitor updates.";
                    icon = "!";
                    bannerBg = Color.FromArgb("#FFF3E0");
                    iconBg = Color.FromArgb("#FF9800");
                    titleColor = Color.FromArgb("#E65100");
                    subtitleColor = Color.FromArgb("#EF6C00");
                    updatedColor = Color.FromArgb("#EF6C00");
                    refreshColor = Color.FromArgb("#EF6C00");
                }
                else
                {
                    level = "Safe";
                    subtitle = "No active warnings in your area";
                    icon = "✓";
                    bannerBg = Color.FromArgb("#E8F5E9");
                    iconBg = Color.FromArgb("#4CAF50");
                    titleColor = Color.FromArgb("#1B5E20");
                    subtitleColor = Color.FromArgb("#2E7D32");
                    updatedColor = Color.FromArgb("#388E3C");
                    refreshColor = Color.FromArgb("#2E7D32");
                }

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    DisasterStatusBanner.BackgroundColor = bannerBg;

                    DisasterStatusIcon.Text = icon;
                    DisasterStatusTitle.Text = level;
                    DisasterStatusSubtitle.Text = subtitle;
                    DisasterStatusUpdated.Text = $"Last updated: {updatedAt:MMM dd, yyyy • HH:mm}";

                    DisasterStatusTitle.TextColor = titleColor;
                    DisasterStatusSubtitle.TextColor = subtitleColor;
                    DisasterStatusUpdated.TextColor = updatedColor;

                    if (DisasterStatusBanner.Content is Grid g && g.Children.Count > 0 && g.Children[0] is Frame f)
                    {
                        f.BackgroundColor = iconBg;
                    }
                });

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    // Refresh button is part of the banner grid at column 2
                    if (DisasterStatusBanner.Content is Grid g)
                    {
                        var refreshBtn = g.Children.OfType<Button>().FirstOrDefault();
                        if (refreshBtn != null)
                        {
                            refreshBtn.TextColor = refreshColor;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MainPage ERROR] RefreshDisasterStatusAsync: {ex.Message}");
            }
        }

        private async Task RefreshAlertsBadgeAsync()
        {
            try
            {
                var count = await AlertService.Instance.GetActiveAlertCountAsync();

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    if (count > 0)
                    {
                        var badgeText = count > 99 ? "99+" : count.ToString();

                        AlertsBadgeLabel.Text = badgeText;
                        AlertsBadgeFrame.IsVisible = true;

                        AlertsNavBadgeLabel.Text = badgeText;
                        AlertsNavBadgeFrame.IsVisible = true;
                    }
                    else
                    {
                        AlertsBadgeFrame.IsVisible = false;
                        AlertsNavBadgeFrame.IsVisible = false;
                    }
                });
            }
            catch
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    AlertsBadgeFrame.IsVisible = false;
                    AlertsNavBadgeFrame.IsVisible = false;
                });
            }
        }

        private async void OnProfileImageTapped(object? sender, TappedEventArgs e)
        {
            try
            {
                var result = await FilePicker.PickAsync(new PickOptions
                {
                    PickerTitle = "Select Profile Picture",
                    FileTypes = FilePickerFileType.Images
                });

                if (result != null)
                {
                    var stream = await result.OpenReadAsync();
                    ProfileImage.Source = ImageSource.FromStream(() => stream);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Unable to select image: " + ex.Message, "OK");
            }
        }

        // Quick Actions Functions
        private async void OnReportIncidentTapped(object? sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new ReportIncidentPage());
        }

        private async void OnMapTapped(object? sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new MapPage());
        }

        private async void OnRefreshStatusClicked(object? sender, EventArgs e)
        {
            await AlertService.Instance.RefreshAsync();
            await RefreshAlertsBadgeAsync();
            await RefreshDisasterStatusAsync();
        }

        private async void OnSosClicked(object? sender, EventArgs e)
        {
            try
            {
                var emergencyType = await DisplayActionSheet(
                    "SOS Emergency",
                    "Cancel",
                    null,
                    "Medical",
                    "Fire",
                    "Flood",
                    "Landslide",
                    "Crime",
                    "Other");

                if (string.IsNullOrWhiteSpace(emergencyType) || emergencyType == "Cancel")
                {
                    return;
                }

                Location? location = null;
                try
                {
                    var request = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
                    location = await Geolocation.Default.GetLocationAsync(request);
                    location ??= await Geolocation.Default.GetLastKnownLocationAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[MainPage] SOS location error: {ex.Message}");
                }

                var locText = location == null
                    ? "Location: Not available"
                    : $"Location: {location.Latitude:F6}, {location.Longitude:F6}";

                var payload =
                    $"SOS Emergency\n" +
                    $"Type: {emergencyType}\n" +
                    $"{locText}\n" +
                    $"Time: {DateTime.Now:MMM dd, yyyy • HH:mm}";

                await Share.Default.RequestAsync(new ShareTextRequest
                {
                    Title = "SOS Emergency",
                    Text = payload
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[MainPage ERROR] SOS: {ex.Message}");
                await DisplayAlert("Error", "Unable to send SOS at this time.", "OK");
            }
        }

        private async void OnAlertsTapped(object? sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new AlertsPage());
        }

        private async void OnEmergencyHotlineTapped(object? sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new EmergencyHotlinePage());
        }

        private async void OnResponseTrackerTapped(object? sender, TappedEventArgs e)
        {
            await Navigation.PushAsync(new ResponseTrackerPage());
        }

        // Bottom Navigation Functions
        private void OnHomeClicked(object? sender, EventArgs e)
        {
            ResetNavigationColors();
            HomeBtn.TextColor = Color.FromArgb("#FF9800");
            // Already on home page
        }

        private async void OnReportsClicked(object? sender, EventArgs e)
        {
            try
            {
                ResetNavigationColors();
                ReportBtn.TextColor = Color.FromArgb("#FF9800");
                await Navigation.PushAsync(new HistoryPageMVVM());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error navigating to reports: {ex.Message}");
                await DisplayAlert("Error", "Failed to open My Reports", "OK");
            }
        }

        private async void OnAlertsNavClicked(object? sender, EventArgs e)
        {
            ResetNavigationColors();
            AlertsBtn.TextColor = Color.FromArgb("#FF9800");
            await Navigation.PushAsync(new AlertsPage());
        }

        private async void OnProfileClicked(object? sender, EventArgs e)
        {
            ResetNavigationColors();
            ProfileBtn.TextColor = Color.FromArgb("#FF9800");
            await Navigation.PushAsync(new ProfilePage());
        }

        private async void OnProfileLogoutClicked(object? sender, EventArgs e)
        {
            Preferences.Remove("LoggedInUserId");
            Preferences.Remove("LoggedInUserEmail");
            Application.Current!.MainPage = new LoginPage();
        }

        // Helper function to reset navigation button colors
        private void ResetNavigationColors()
        {
            HomeBtn.TextColor = Color.FromArgb("#666");
            ReportBtn.TextColor = Color.FromArgb("#666");
            AlertsBtn.TextColor = Color.FromArgb("#666");
            ProfileBtn.TextColor = Color.FromArgb("#666");
        }
    }
}
